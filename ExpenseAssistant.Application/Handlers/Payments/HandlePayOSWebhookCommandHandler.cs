using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;
using ExpenseAssistant.Domain.Enums.Payment;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Application.Handlers.Payments
{
	public class HandlePayOSWebhookCommandHandler : IRequestHandler<HandlePayOSWebhookCommand, HandleWebhookResponse>
	{
		private readonly IPayOSService _payOSService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMemoryCache _memoryCache;
		private readonly ILogger<HandlePayOSWebhookCommandHandler> _logger;

		private const long PAYOS_TEST_ORDER_CODE = 123;

		public HandlePayOSWebhookCommandHandler(IPayOSService payOSService, IUnitOfWork unitOfWork, IMemoryCache memoryCache, ILogger<HandlePayOSWebhookCommandHandler> logger)
		{
			_payOSService = payOSService;
			_unitOfWork = unitOfWork;
			_memoryCache = memoryCache;
			_logger = logger;
		}

		public async Task<HandleWebhookResponse> Handle(HandlePayOSWebhookCommand request, CancellationToken cancellationToken)
		{
			var verifiedData = await _payOSService.VerifyWebhook(request.WebhookRequest);

			if (verifiedData.OrderCode == PAYOS_TEST_ORDER_CODE)
			{
				return new HandleWebhookResponse
				{
					IsTestWebhook = true,
					Message = "Webhook test received successfully",
					Membership = null
				};
			}

			if (verifiedData.Code != "00")
			{
				_logger.LogWarning("Payment webhook received with unsuccessful code: {Code}, Desc: {Desc}, OrderCode: {OrderCode}",
					verifiedData.Code, verifiedData.Desc, verifiedData.OrderCode);
				throw new BaseException(StatusCodes.Status400BadRequest, $"Thanh toán không thành công");
			}

			_unitOfWork.BeginTransaction();

			try
			{
				var cacheKey = $"payment_order_{verifiedData.OrderCode}";
				if (!_memoryCache.TryGetValue(cacheKey, out PaymentOrderMapping? mapping) || mapping == null)
				{
					_logger.LogError("Payment order mapping not found in cache for OrderCode: {OrderCode}", verifiedData.OrderCode);
					throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy thông tin thanh toán.");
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

				// Vô hiệu hóa tất cả membership active cũ của user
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
					Source = PaymentSource.PayOS.ToString(),
					IsActive = true,
				};

				await _unitOfWork.GetRepository<Membership>().InsertAsync(membership);
				await _unitOfWork.SaveAsync();

				_memoryCache.Remove(cacheKey);

				_unitOfWork.CommitTransaction();

				return new HandleWebhookResponse
				{
					IsTestWebhook = false,
					Membership = membership,
					Message = "Thanh toán thành công!"
				};
			}
			catch (Exception)
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}

