using ExpenseAssistant.Application.Queries.Budget;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetDateRangeListQueryHandler(ILogger<BudgetDateRangeListQueryHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<BudgetDateRangeListQuery, List<GetBudgetDateRangeResponse>>
    {
        private ILogger<BudgetDateRangeListQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<List<GetBudgetDateRangeResponse>> Handle(BudgetDateRangeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = UserContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var allActiveBudgets = await UnitOfWork.GetRepository<Budget>()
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

                if (allActiveBudgets.Count == 0)
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageBudgetNotFound);

                var response = MergeContainedRanges(allActiveBudgets);

                return response;
            } 
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get BudgetDateRangeList. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        private static List<GetBudgetDateRangeResponse> MergeContainedRanges(IEnumerable<GetBudgetDateRangeResponse> ranges)
        {
            List<GetBudgetDateRangeResponse> result = [];

            foreach (var range in ranges)
            {
                var isContained = result.Any(r =>
                    r.StartDate <= range.StartDate &&
                    r.EndDate >= range.EndDate);

                if (isContained)
                    continue;

                result = result
                    .Where(r => !(range.StartDate <= r.StartDate && range.EndDate >= r.EndDate))
                    .ToList();

                result.Add(range);
            }

            return result.OrderBy(r => r.StartDate).ToList();
        }
    }
}

