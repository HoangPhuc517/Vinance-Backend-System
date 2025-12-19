using ExpenseAssistant.Application.Queries.Budget;
using System.Threading;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetDetailQueryHandler(IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<BudgetDetailQuery, GetBudgetDetailResponse>
    {
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IMapper Mapper => mapper;

        public async Task<GetBudgetDetailResponse> Handle(BudgetDetailQuery request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            // Check budget exists
            var budget = await UnitOfWork.GetRepository<Budget>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.Id == request.Id &&
                    s.UserId == userId &&
                    !s.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            var result = Mapper.Map<GetBudgetDetailResponse>(budget);

            var dailyExpenses = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .AsNoTracking()
                .Where(s =>
                    s.UserId == budget.UserId &&
                    s.CategoryId == budget.CategoryId &&
                    s.TransactionDate >= budget.StartDate &&
                    s.TransactionDate <= budget.EndDate && 
                    !s.DeletedTime.HasValue)
                .GroupBy(s => s.TransactionDate.Date)
                .Select(d => new
                {
                    TransactionDate = d.Key,
                    Amount = d.Sum(s => s.Amount),
                })
                .ToListAsync(cancellationToken);


            var daysInRange = Enumerable.Range(0, (budget.EndDate - budget.StartDate).Days + 1)
                .Select(i => budget.StartDate.AddDays(i))
                .ToList();

            result.DailyExpenses = daysInRange
                .Select(day => new DailyExpenseDto
                {
                    TransactionDate = day,
                    Amount = dailyExpenses.FirstOrDefault(r => r.TransactionDate.Date == day.Date)?.Amount ?? 0
                })
                .ToList();

            var calculateStatisticData = CalculateStatisticData(budget);

            result.ExpectedTotalSpending = calculateStatisticData.ExpectedTotalSpending;
            result.ActualAverageDailySpending = calculateStatisticData.ActualAverageDailySpending;
            result.RecommendedDailySpending = calculateStatisticData.RecommendedDailySpending;

            if (result.ExpectedTotalSpending < budget.Amount)
            {
                result.MaxAmount = budget.Amount;
            }
            else
            {
                result.MaxAmount = result.ExpectedTotalSpending;
            }

            var today = DateTimeOffset.UtcNow;

            decimal currentData = 0;
            foreach (var dailyExpense in result.DailyExpenses)
            {
                if (dailyExpense.TransactionDate.Date < today.Date)
                {
                    currentData += dailyExpense.Amount;
                    dailyExpense.Data = currentData;
                }
                else
                {
                    currentData += result.ActualAverageDailySpending;
                    dailyExpense.Data = currentData;
                }
            }

            var defaultCat = await UnitOfWork.GetRepository<DefaultCategory>()
                .Entities
                .Where(s => s.Id == budget.CategoryId)
                .Select(s => new { s.Name, s.Icon })
                .FirstOrDefaultAsync(cancellationToken);

            if (defaultCat != null)
            {
                result.CategoryName = defaultCat.Name ?? "Không xác định";
                result.CategoryIcon = defaultCat.Icon ?? "❓";
            }
            else
            {
                var personalCat = await UnitOfWork.GetRepository<PersonalCategory>()
                    .Entities
                    .Where(s => s.Id == budget.CategoryId && s.UserId == userId)
                    .Select(s => new { s.Name, s.Icon })
                    .FirstOrDefaultAsync(cancellationToken);

                result.CategoryName = personalCat?.Name ?? "Không xác định";
                result.CategoryIcon = personalCat?.Icon ?? "❓";
            }

            return result;
        }

        public static GetBudgetDetailResponse CalculateStatisticData(Budget budget)
        {
            var result = new GetBudgetDetailResponse();

            var today = DateTimeOffset.UtcNow;
            var estimateDate = budget.EndDate < today ? budget.EndDate : today;

            var totalDays = (decimal)(budget.EndDate.Date - budget.StartDate.Date).TotalDays;
            var elapsedDays = (decimal)(estimateDate.Date - budget.StartDate.Date).TotalDays;
            var remainingDays = (decimal)(budget.EndDate.Date - today.Date).TotalDays;

            // Tránh chia với 0
            if (totalDays <= 0) totalDays = 1;
            if (elapsedDays <= 0) elapsedDays = 1;
            if (remainingDays < 0) remainingDays = 0;

            var remainingBudget = budget.Amount - budget.AmountUsed;

            // Tính estimate chi tiêu
            var isNotStarted = today < budget.StartDate;
            var isEnded = today > budget.EndDate;

            if (isEnded)
            {
                result.ActualAverageDailySpending = budget.AmountUsed / totalDays;
                result.RecommendedDailySpending = 0;
            }
            else if (isNotStarted)
            {
                result.ActualAverageDailySpending = 0;
                result.RecommendedDailySpending = budget.Amount / totalDays;
            }
            else
            {
                result.ActualAverageDailySpending = budget.AmountUsed / elapsedDays;
                if (remainingDays > 0)
                {
                    result.RecommendedDailySpending = remainingBudget / remainingDays;
                } else
                {
                    result.RecommendedDailySpending = remainingBudget;
                }
            }

            result.ExpectedTotalSpending = result.ActualAverageDailySpending * totalDays;

            return result;
        }
    }
}
