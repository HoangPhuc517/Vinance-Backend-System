using ExpenseAssistant.Application.Queries.Budget;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Linq.Expressions;
namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetListQueryHandler : IRequestHandler<BudgetListQuery, GetListBudgetResponse>
    {
        private readonly ILogger<BudgetListQueryHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public BudgetListQueryHandler(
            ILogger<BudgetListQueryHandler> logger,
            IUserContextService userContextService,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _userContextService = userContextService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<GetListBudgetResponse> Handle(BudgetListQuery request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var filter = request.GetListBudgetRequest;
            var response = new GetListBudgetResponse();

            var startLocal = DateTime.ParseExact(filter.StartDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            var endLocal = DateTime.ParseExact(filter.EndDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            var startDate = new DateTimeOffset(startLocal, TimeSpan.FromHours(7)).ToUniversalTime();
            var endDate = new DateTimeOffset(endLocal.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();

            var budgetRepo = _unitOfWork.GetRepository<Budget>();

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
                pageIndex: filter.PageNumber,
                pageSize: filter.PageSize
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

            response.Budgets = _mapper.Map<BasePaginatedList<BudgetListItemDto>>(paginatedBudgets);

            // Xử lý category
            if (response.Budgets.Items.Any())
            {
                var categoryIds = response.Budgets.Items
                    .Select(e => e.CategoryId)
                    .Distinct()
                    .ToList();

                var categoryInfo = new Dictionary<Guid, (string Name, string Icon)>();

                // Xử lý default
                var defaultCats = await _unitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .Where(c => categoryIds.Contains(c.Id))
                    .Select(c => new { c.Id, c.Name, c.Icon })
                    .ToListAsync(cancellationToken);

                foreach (var cat in defaultCats)
                    categoryInfo[cat.Id] = (cat.Name, cat.Icon);

                // Xử lý personal
                var personalCats = await _unitOfWork.GetRepository<PersonalCategory>()
                    .Entities
                    .Where(c => categoryIds.Contains(c.Id) && c.UserId == userId)
                    .Select(c => new { c.Id, c.Name, c.Icon })
                    .ToListAsync(cancellationToken);

                foreach (var cat in personalCats)
                    categoryInfo[cat.Id] = (cat.Name, cat.Icon);

                // Gán name và icon của category
                foreach (var budget in response.Budgets.Items)
                {
                    if (categoryInfo.TryGetValue(budget.CategoryId, out var category))
                    {
                        budget.CategoryName = category.Name;
                        budget.CategoryIcon = category.Icon;
                    }
                    else
                    {
                        budget.CategoryName = "Không xác định";
                        budget.CategoryIcon = "default-icon";
                    }
                }
            }

            return response;
        }
    }
}
