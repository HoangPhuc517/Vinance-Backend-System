namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
    public class ExpenseResponse
    {
        public Guid Id { get; set; }
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public bool IsEvent { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public CategoryInfo Category { get; set; } = null!;
    }

    public class CategoryInfo
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Name { get; set; } = null!;
        public string? Icon { get; set; }
        public string? Type { get; set; }
    }
}
