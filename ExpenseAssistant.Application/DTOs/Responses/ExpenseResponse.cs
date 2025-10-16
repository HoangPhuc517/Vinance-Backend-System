namespace ExpenseAssistant.Application.DTOs.Responses
{
    public class ExpenseResponse
    {
        public Guid Id { get; set; }
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public bool IsEvent { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string? CategoryIcon { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
    }
}
