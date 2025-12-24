namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class UpdateDebtTransactionRequest
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        [NotFutureDate]
        public DateTimeOffset TransactionDate { get; set; }
        public Guid? DebtId { get; set; }
        public Guid CategoryId { get; set; }
        public string? Owner { get; set; }
        [FutureDate]
        public DateTimeOffset? EstimateDate { get; set; }
    }
}
