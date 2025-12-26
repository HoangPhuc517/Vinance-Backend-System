using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;
using ExpenseAssistant.Domain.Enums.Payment;
using ExpenseAssistant.Domain.ValueObjects;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Application.Handlers.Payments
{
	public class HandleMomoIpnCommandHandler : IRequestHandler<HandleMomoIpnCommand, HandleWebhookResponse>
	{
		private readonly IMomoService _momoService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMemoryCache _memoryCache;
		private readonly ILogger<HandleMomoIpnCommandHandler> _logger;
		private readonly IBalanceUtil _balanceUtil;

		public HandleMomoIpnCommandHandler(IMomoService momoService, IUnitOfWork unitOfWork, IMemoryCache memoryCache, ILogger<HandleMomoIpnCommandHandler> logger, IBalanceUtil balanceUtil)
		{
			_momoService = momoService;
			_unitOfWork = unitOfWork;
			_memoryCache = memoryCache;
			_logger = logger;
			_balanceUtil = balanceUtil;
		}

		public async Task<HandleWebhookResponse> Handle(HandleMomoIpnCommand request, CancellationToken cancellationToken)
		{
			var verifiedData = await _momoService.VerifyIpnCallback(request.IpnRequest);

			if (verifiedData.ResultCode != 0)
			{
				return new HandleWebhookResponse
				{
					IsTestWebhook = false,
					Message = $"Thanh toán không thành công: {verifiedData.Message}",
					Membership = null
				};
			}

			_unitOfWork.BeginTransaction();

			try
			{
				var cacheKey = $"momo_payment_order_{verifiedData.OrderId}";
				PaymentOrderMapping? mapping = null;

				if (_memoryCache.TryGetValue(cacheKey, out PaymentOrderMapping? cachedMapping))
				{
					mapping = cachedMapping;
				}
				else
				{
					throw new BaseException(StatusCodes.Status404NotFound,
						$"Không tìm thấy thông tin. OrderId: {verifiedData.OrderId}. " +
						$"Có thể cache đã hết hạn. Vui lòng kiểm tra lại từ return URL.");
				}

				var recentCutoff = DateTimeOffset.UtcNow.AddMinutes(-5);
				var existingMembership = await _unitOfWork.GetRepository<Membership>()
					.Entities
					.Where(m => m.UserId == mapping.UserId &&
								m.SubscriptionId == mapping.SubscriptionId &&
								m.DeletedTime == null &&
								m.CreatedTime >= recentCutoff)
					.OrderByDescending(m => m.CreatedTime)
					.FirstOrDefaultAsync(cancellationToken);

				if (existingMembership != null)
				{

					_unitOfWork.CommitTransaction();
					return new HandleWebhookResponse
					{
						IsTestWebhook = false,
						Membership = existingMembership,
						Message = "Gói dịch vụ hiện tại của bạn chưa đến hạn"
					};
				}

				var subscription = await _unitOfWork.GetRepository<Subscription>()
					.Entities.FirstOrDefaultAsync(x => x.Id == mapping.SubscriptionId, cancellationToken);

				if (subscription == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, "Gói đăng ký không tồn tại.");
				}

				var user = await _unitOfWork.GetRepository<User>()
					.Entities.FirstOrDefaultAsync(x => x.Id == mapping.UserId, cancellationToken);

				if (user == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, "Người dùng không tồn tại.");
				}

				var activeMemberships = await _unitOfWork.GetRepository<Membership>()
					.Entities
					.Where(m => m.UserId == mapping.UserId
						&& m.IsActive
						&& !m.DeletedTime.HasValue)
					.ToListAsync(cancellationToken);

				foreach (var activeMembership in activeMemberships)
				{
					activeMembership.IsActive = false;
				}

				var startDate = DateTimeOffset.UtcNow.ToUniversalTime();
				var endDate = startDate.AddDays(subscription.DurationInDays);

				var membership = new Membership
				{
					UserId = mapping.UserId,
					SubscriptionId = mapping.SubscriptionId,
					StartDate = startDate,
					EndDate = endDate,
					IsAutoRenew = false,
					Source = PaymentSource.Momo.ToString(),
					IsActive = true,
				};

				var repo = _unitOfWork.GetRepository<DefaultCategory>();

				var cate = await repo.Entities
									.FirstOrDefaultAsync(c => c.Name.Contains(Service.service) && !c.DeletedTime.HasValue, cancellationToken);

				if (cate == null)
				{
					cate = await repo.Entities
						.FirstOrDefaultAsync(c => c.Type == CategoryType.TransferBank.ToString() && !c.DeletedTime.HasValue, cancellationToken);
				}

				var wallet = await _unitOfWork.GetRepository<Wallet>()
					.Entities
					.Include(w => w.WalletType)
					.FirstOrDefaultAsync(w => w.UserId == mapping.UserId && w.WalletType.Code == WalletTypeCodeEnum.CASH.ToString(), cancellationToken);

				var transaction = new Transaction
				{
					Note = $"Thanh toán thành công gói {subscription.Name}",
					UserId = mapping.UserId,
					Amount = verifiedData.Amount,
					CategoryId = cate.Id,
					WalletId = wallet.Id,
					TransactionDate = (DateTimeOffset)DateTimeHelper.ParseToUtc(DateTimeOffset.UtcNow.ToString("dd/MM/yyyy")),
				};

				await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

				await _balanceUtil.AdjustBalanceForWalletAsync(wallet.Id, verifiedData.Amount, BalanceEnum.Minus);

				await _unitOfWork.GetRepository<Membership>().InsertAsync(membership);
				await _unitOfWork.SaveAsync();

				_memoryCache.Remove(cacheKey);

				_unitOfWork.CommitTransaction();

				return new HandleWebhookResponse
				{
					IsTestWebhook = false,
					Membership = membership,
					Message = "Thanh toán thành công"
				};
			}

			catch
			{
				_logger.LogError("Error processing MoMo IPN: OrderId={OrderId}", verifiedData.OrderId);
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}

