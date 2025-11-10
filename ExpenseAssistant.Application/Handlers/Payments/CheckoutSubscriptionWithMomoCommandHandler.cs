using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Application.Handlers.Payments
{
	public class CheckoutSubscriptionWithMomoCommandHandler : IRequestHandler<CheckoutSubscriptionWithMomoCommand, string>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly IMomoService _momoService;
		private readonly IMemoryCache _memoryCache;
		private readonly ILogger<CheckoutSubscriptionWithMomoCommandHandler> _logger;

		public CheckoutSubscriptionWithMomoCommandHandler(
			IUnitOfWork unitOfWork,
			IUserContextService userContextService,
			IMomoService momoService,
			IMemoryCache memoryCache,
			ILogger<CheckoutSubscriptionWithMomoCommandHandler> logger)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
			_momoService = momoService;
			_memoryCache = memoryCache;
			_logger = logger;
		}

		public async Task<string> Handle(CheckoutSubscriptionWithMomoCommand request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			
			var subscription = await _unitOfWork.GetRepository<Subscription>()
				.Entities.FirstOrDefaultAsync(x => x.Id == request.SubscriptionId, cancellationToken);

			if (subscription == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Gói đăng ký không tồn tại.");
			}

			if (!subscription.IsActive)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Gói đăng ký không còn hoạt động.");
			}

			var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var random = new Random().Next(1000, 9999);
			var orderId = $"{timestamp}{random}";
			var requestId = Guid.NewGuid().ToString();
			
			var amountInXu = (long)Math.Round(subscription.Price);
			var quantity = 1;
			var totalPriceInXu = (long)subscription.Price * quantity;

			var item = new MomoItem
			{
				Id = subscription.Id.ToString(),
				Name = subscription.Name, 
				Price = (long)subscription.Price, 
				Currency = "VND", 
				Quantity = quantity, 
				TotalPrice = totalPriceInXu 
			};

			var items = new List<MomoItem> { item };

			var paymentResult = await _momoService.CreatePaymentLink(
				orderId: orderId,
				amount: amountInXu,
				orderInfo: subscription.Name,
				requestId: requestId,
				items: items
			);

			var cacheKey = $"momo_payment_order_{paymentResult.OrderId}";
			var mapping = new PaymentOrderMapping
			{
				SubscriptionId = request.SubscriptionId,
				UserId = userId.Value
			};

			var cacheOptions = new MemoryCacheEntryOptions
			{
				AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
			};

			_memoryCache.Set(cacheKey, mapping, cacheOptions);

			return paymentResult.PaymentUrl;
		}
	}
}

