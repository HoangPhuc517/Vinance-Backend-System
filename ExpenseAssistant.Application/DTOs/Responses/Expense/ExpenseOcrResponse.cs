namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
    public class ExpenseOcrResponse
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; } = 0;
        public string Currency { get; set; } = "VND";
        public DateTimeOffset TransactionDate { get; set; } = DateTimeOffset.Now;
        public CategoryInfo CategoryInfo { get; set; } = new CategoryInfo();
    }
}
