using ExpenseAssistant.Application.Queries.Subscriptions;

namespace ExpenseAssistant.Application.Handlers.Subscriptions
{
    public class GetSubscriptionMembershipHistoryQueryHandler : IRequestHandler<GetSubscriptionMembershipHistoryQuery, SubscriptionMembershipHistoryResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetSubscriptionMembershipHistoryQueryHandler> _logger;
        private readonly IUserContextService _userContextService;

        public GetSubscriptionMembershipHistoryQueryHandler(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            ILogger<GetSubscriptionMembershipHistoryQueryHandler> logger,
            IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _userContextService = userContextService;
        }

        public async Task<SubscriptionMembershipHistoryResponse> Handle(GetSubscriptionMembershipHistoryQuery request, CancellationToken cancellationToken)
        {
           
                var userId = _userContextService.GetUserId();
              
                var subscription = await _unitOfWork.GetRepository<Subscription>()
                    .FirstOrDefaultWithIncludesAsync(
                        predicate: s => s.Id == request.SubscriptionId && !s.DeletedTime.HasValue,
                        includes: q => q.Include(s => s.Memberships.Where(m => m.UserId == userId && !m.DeletedTime.HasValue))
                    );

                if (subscription == null)
                {
                    throw new KeyNotFoundException($"Subscription with ID {request.SubscriptionId} not found");
                }

                var response = new SubscriptionMembershipHistoryResponse
                {
                    Subscription = new SubscriptionInfo
                    {
                        Id = subscription.Id,
                        Name = subscription.Name,
                        Price = subscription.Price,
                        DurationInDays = subscription.DurationInDays,
                        Description = subscription.Description,
                        Memberships = subscription.Memberships
                            .OrderByDescending(m => m.CreatedTime)
                            .Select(m => new MembershipHistoryItem
                            {
                                Id = m.Id,
                                StartDate = m.StartDate,
                                EndDate = m.EndDate,
                                Source = m.Source,
                                IsActive = m.IsActive,
                                OcrUsageCount = m.OcrUsageCount,
                                BudgetUsageCount = m.BudgetUsageCount,
                                SavingGoalUsageCount = m.SavingGoalUsageCount,
                                CategoryUsageCount = m.CategoryUsageCount,
                                CreatedTime = m.CreatedTime
                            })
                            .ToList()
                    }
                };

                return response;
        }
    }
}

