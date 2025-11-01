namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
    public class ExpenseOcrResponse
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public CategoryInfo CategoryInfo { get; set; } = new CategoryInfo();
    }
}
