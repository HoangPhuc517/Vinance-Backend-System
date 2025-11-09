using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Application.Handlers.Payments
{
	public class CheckoutSubscriptionWithPayOSCommandHandler : IRequestHandler<CheckoutSubscriptionWithPayOSCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IPayOSService _payOSService;
        private readonly IMemoryCache _memoryCache;

        public CheckoutSubscriptionWithPayOSCommandHandler(
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            IPayOSService payOSService,
            IMemoryCache memoryCache)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _payOSService = payOSService;
            _memoryCache = memoryCache;
        }

        public async Task<string> Handle(CheckoutSubscriptionWithPayOSCommand request, CancellationToken cancellationToken)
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

            var paymentResult = await _payOSService.CreatePaymentLink(
                subscription.Name,
                1,
                (int)subscription.Price,
                $"Thanh toan {subscription.Name}");

            var cacheKey = $"payment_order_{paymentResult.OrderCode}";
            var mapping = new PaymentOrderMapping
            {
                SubscriptionId = request.SubscriptionId,
                UserId = userId.Value
            };

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24),
            };

            _memoryCache.Set(cacheKey, mapping, cacheOptions);

            return paymentResult.PaymentLink;
        }
    }
}
