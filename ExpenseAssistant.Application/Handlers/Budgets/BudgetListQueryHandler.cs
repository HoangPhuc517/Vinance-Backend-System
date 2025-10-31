using ExpenseAssistant.Application.Queries.Budget;
using ExpenseAssistant.Application.Utils.Interface;
using System.Linq.Expressions;
namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetListQueryHandler(ILogger<BudgetListQueryHandler> logger, IUserContextService userContextService, IMapper mapper, IUnitOfWork unitOfWork, ICategoryUtil categoryUtil) : IRequestHandler<BudgetListQuery, GetListBudgetResponse>
    {
        private ILogger<BudgetListQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICategoryUtil CategoryUtil => categoryUtil;

        public async Task<GetListBudgetResponse> Handle(BudgetListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = UserContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var filter = request.GetListBudgetRequest;
                var response = new GetListBudgetResponse();

                var startLocal = DateTime.ParseExact(filter.StartDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                var endLocal = DateTime.ParseExact(filter.EndDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                var startDate = new DateTimeOffset(startLocal, TimeSpan.FromHours(7)).ToUniversalTime();
                var endDate = new DateTimeOffset(endLocal.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();

                var budgetRepo = UnitOfWork.GetRepository<Budget>();

                Expression<Func<Budget, bool>> predicate = s =>
                    s.UserId == userId &&
                    !s.DeletedTime.HasValue &&
                    (filter.CategoryId == null || s.CategoryId == filter.CategoryId) &&
                    s.StartDate >= startDate &&
                    s.EndDate <= endDate;

                var paginatedBudgets = await budgetRepo.GetPaginationWithIncludesAsync(
                    keyword: null,
                    predicate: predicate,
                    includes: null,
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    cancellationToken: cancellationToken
                );

                var allMatchingBudgets = await budgetRepo.Entities
                    .Where(predicate)
                    .Select(b => new { b.Amount, b.AmountUsed })
                    .ToListAsync(cancellationToken);

                response.TotalBudgetAmount = allMatchingBudgets.Sum(b => b.Amount);
                response.UsedBudgetAmount = allMatchingBudgets.Sum(b => b.AmountUsed);
                response.RemainingBudgetAmount = response.TotalBudgetAmount - response.UsedBudgetAmount;
                response.RemainingDays = endDate >= DateTimeOffset.UtcNow
                    ? (int)(endDate.AddDays(1) - DateTimeOffset.UtcNow).TotalDays
                    : 0;

                response.Budgets = Mapper.Map<BasePaginatedList<BudgetListItemDto>>(paginatedBudgets);

                // Xử lý category
                if (response.Budgets.Items.Count > 0)
                {

                    var categoryIds = response.Budgets.Items.Select(x => x.CategoryId).Distinct();
                    var categories = await CategoryUtil.GetCategoriesAsync(categoryIds, userId);

                    foreach (var b in response.Budgets.Items)
                    {
                        if (categories.TryGetValue(b.CategoryId, out var cat))
                        {
                            b.CategoryName = cat.Name;
                            b.CategoryIcon = cat.Icon ?? "default-icon";
                        }
                        else
                        {
                            b.CategoryName = "Không xác định";
                            b.CategoryIcon = "default-icon";
                        }
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get BudgetList. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
