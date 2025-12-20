namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
    public class ExpenseDetailResponse
    {
        public Guid Id { get; set; }
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public bool IsEvent { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public string? InvoiceBase64 { get; set; } = null;
        public CategoryInfo Category { get; set; } = null!;
        public WalletResponse Wallet { get; set; } = null!;
    }
}
