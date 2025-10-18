using ExpenseAssistant.Application.Queries.Budget;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetDateRangeListQueryHandler : IRequestHandler<BudgetDateRangeListQuery, List<GetBudgetDateRangeResponse>>
    {
        private readonly ILogger<BudgetDateRangeListQueryHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;

        public BudgetDateRangeListQueryHandler(
            ILogger<BudgetDateRangeListQueryHandler> logger,
            IUserContextService userContextService,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GetBudgetDateRangeResponse>> Handle(BudgetDateRangeListQuery request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var allActiveBudgets = await _unitOfWork.GetRepository<Budget>()
                .Entities
                .AsNoTracking()
                .Where(s =>
                    s.UserId == userId &&
                    s.EndDate > DateTimeOffset.UtcNow &&
                    !s.DeletedTime.HasValue)
                .Select(b => new GetBudgetDateRangeResponse { StartDate = b.StartDate, EndDate = b.EndDate })
                .OrderBy(b => b.StartDate)
                .ThenBy(b => b.EndDate)
                .ToListAsync(cancellationToken);

            if (!allActiveBudgets.Any())
                throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageBudgetNotFound);

            var response = MergeContainedRanges(allActiveBudgets);

            return response;
        }

        private List<GetBudgetDateRangeResponse> MergeContainedRanges(List<GetBudgetDateRangeResponse> ranges)
        {
            var result = new List<GetBudgetDateRangeResponse>();

            foreach (var range in ranges)
            {
                var isContained = result.Any(r =>
                    r.StartDate <= range.StartDate &&
                    r.EndDate >= range.EndDate);

                if (isContained)
                {
                    continue;
                }

                result = result
                    .Where(r => !(range.StartDate <= r.StartDate && range.EndDate >= r.EndDate))
                    .ToList();

                result.Add(range);
            }

            return result.OrderBy(r => r.StartDate).ToList();
        }
    }
}

