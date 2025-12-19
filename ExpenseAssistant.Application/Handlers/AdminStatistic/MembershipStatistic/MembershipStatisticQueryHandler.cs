namespace ExpenseAssistant.Application.Handlers.AdminStatistic.MembershipStatistic
{
    public class MembershipStatisticQueryHandler : IRequestHandler<MembershipStatisticQuery, BasePaginatedList<MembershipStatisticResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly ILogger<MembershipStatisticQueryHandler> _logger;

        public MembershipStatisticQueryHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper, ILogger<MembershipStatisticQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BasePaginatedList<MembershipStatisticResponse>> Handle(MembershipStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = request.filter;
                var fromDate = DateTimeHelper.ParseToUtc(filter.FromDate);
                var toDate = DateTimeHelper.ParseToUtc(filter.ToDate);

                var memberships = await _unitOfWork.GetRepository<Membership>().GetPaginationWithIncludesAsync(
                    keyword: filter.Keyword,
                    predicate: m => !m.DeletedTime.HasValue
                        && (!fromDate.HasValue || m.CreatedTime >= fromDate.Value)
                        && (!toDate.HasValue || m.CreatedTime <= toDate.Value)
                        && (filter.IsAutoRenew == null || m.IsAutoRenew == filter.IsAutoRenew.Value)
                        && (filter.SubscriptionId == null || m.SubscriptionId == filter.SubscriptionId.Value)
                        && m.Subscription.Price > 0,
                    includes: m => m.Include(x => x.User).Include(x => x.Subscription),
                    searchInNavigationProperties:
                    [
                        m => m.User.FullName,
                        m => m.Subscription.Name
                    ],
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    orderBy: m => m.CreatedTime,
                    isDescending: true,
                    cancellationToken: cancellationToken);

                return _mapper.Map<BasePaginatedList<MembershipStatisticResponse>>(memberships);
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING membership statistics.");
                throw;
            }
        }
    }
}
