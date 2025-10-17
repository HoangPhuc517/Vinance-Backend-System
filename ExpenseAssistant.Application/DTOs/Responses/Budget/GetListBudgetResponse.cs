namespace ExpenseAssistant.Application.DTOs.Responses.Budget
{
    public class GetListBudgetResponse
    {
        public decimal TotalBudgetAmount { get; set; }
        public decimal RemainingBudgetAmount { get; set; }
        public decimal UsedBudgetAmount { get; set; }
        public int RemainingDays { get; set; }
        public BasePaginatedList<BudgetListItemDto> Budgets { get; set; }
    }

    public class BudgetListItemDto
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryIcon { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public double Amount { get; set; }
        public double AmountUsed { get; set; }
    }
}
