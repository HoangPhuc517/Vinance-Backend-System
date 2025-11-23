namespace ExpenseAssistant.Application.DTOs.Responses.Budget
{
    public class GetBudgetDetailResponse
    {
        public Guid Id { get; set; }
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountUsed { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryIcon { get; set; } = string.Empty;
        public decimal RecommendedDailySpending { get; set; }
        public decimal ExpectedTotalSpending { get; set; }
        public decimal ActualAverageDailySpending { get; set; }
        public decimal MaxAmount { get; set; }
        public List<DailyExpenseDto> DailyExpenses { get; set; } = new List<DailyExpenseDto>();
    }

    public class DailyExpenseDto
    {
        public DateTimeOffset TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public decimal Data { get; set; }
    }
}
