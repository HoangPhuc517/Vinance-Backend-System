using ExpenseAssistant.Application.DTOs.Responses.Budget;
using ExpenseAssistant.Application.Utils.Interface;
namespace ExpenseAssistant.Infrastructure.Services
{
    public class BudgetUtil : IBudgetUtil
    {
        private readonly IUnitOfWork _unitOfWork;

        public BudgetUtil(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<decimal> CalculateAmountUsed(Budget budget)
        {
            return await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .AsNoTracking()
                .Where(s =>
                    s.UserId == budget.UserId &&
                    s.CategoryId == budget.CategoryId &&
                    s.TransactionDate >= budget.StartDate &&
                    s.TransactionDate <= budget.EndDate)
                .SumAsync(s => s.Amount);
        }


        public async Task<GetBudgetDetailResponse> GetBudgetDetail(Budget budget, CancellationToken cancellationToken)
        {
            var dailyExpenses = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .AsNoTracking()
                .Where(s =>
                    s.UserId == budget.UserId &&
                    s.CategoryId == budget.CategoryId &&
                    s.TransactionDate >= budget.StartDate &&
                    s.TransactionDate <= budget.EndDate)
                .Select(s => new DailyExpenseDto
                {
                    TransactionDate = s.TransactionDate.Value,
                    Amount = s.Amount,
                })
                .ToListAsync(cancellationToken);

            var today = DateTimeOffset.UtcNow;
            var estimateDate = budget.EndDate < today ? budget.EndDate : today;

            var totalDays = (decimal)(budget.EndDate - budget.StartDate).TotalDays;
            var elapsedDays = (decimal)(estimateDate - budget.StartDate).TotalDays;
            var remainingDays = (decimal)(budget.EndDate - today).TotalDays;

            // Tránh chia với 0
            if (totalDays <= 0) totalDays = 1;
            if (elapsedDays <= 0) elapsedDays = 1;
            if (remainingDays < 0) remainingDays = 0;

            var remainingBudget = budget.Amount - budget.AmountUsed;

            // Tính estimate chi tiêu
            var isNotStarted = today < budget.StartDate;
            var isEnded = today > budget.EndDate;

            var expectedDailySpending = budget.Amount / totalDays;

            var actualDailySpending = isNotStarted
                ? 0
                : isEnded
                    ? budget.AmountUsed / totalDays
                    : budget.AmountUsed / elapsedDays;

            var recommendedDailySpending = isEnded
                ? 0
                : remainingDays > 0
                    ? remainingBudget / remainingDays
                    : 0;

            return new GetBudgetDetailResponse
            {
                Id = budget.Id,
                Note = budget.Note,
                Amount = budget.Amount,
                AmountUsed = budget.AmountUsed,
                StartDate = budget.StartDate,
                EndDate = budget.EndDate,
                CategoryId = budget.CategoryId,
                CategoryIcon = null,
                CategoryName = null,
                RecommendedDailySpending = recommendedDailySpending,
                ExpectedTotalSpending = expectedDailySpending,
                ActualAverageDailySpending = actualDailySpending,
                DailyExpenses = dailyExpenses
            };
        }
    }
}
