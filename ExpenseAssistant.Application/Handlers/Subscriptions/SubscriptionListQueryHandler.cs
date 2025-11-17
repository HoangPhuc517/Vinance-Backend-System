using ExpenseAssistant.Application.DTOs.Responses.Subscription;
using ExpenseAssistant.Application.Queries.Subscriptions;

namespace ExpenseAssistant.Application.Handlers.Subscriptions
{
	public class SubscriptionListQueryHandler : IRequestHandler<SubscriptionListQuery, BasePaginatedList<SubscriptionResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<SubscriptionListQueryHandler> _logger;

        public SubscriptionListQueryHandler(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            ILogger<SubscriptionListQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BasePaginatedList<SubscriptionResponse>> Handle(SubscriptionListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = request.Request;

                var paginatedSubscriptions = await _unitOfWork.GetRepository<Subscription>().GetPaginationWithIncludesAsync(
                    keyword: filter.Keyword,
                    predicate: s =>
					!s.DeletedTime.HasValue &&
					(filter.IsActive == null || s.IsActive == filter.IsActive),
                    includes: null,
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    cancellationToken: cancellationToken);

                var result = _mapper.Map<BasePaginatedList<SubscriptionResponse>>(paginatedSubscriptions);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subscription list");
                throw;
            }
        }
    }
}

