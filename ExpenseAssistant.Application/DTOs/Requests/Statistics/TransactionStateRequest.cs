namespace ExpenseAssistant.Application.DTOs.Requests.Statistics
{
    public class TransactionStateRequest
    {
        [DataType(DataType.Date)]
        [Required]
        public string StartDate { get; set; }
        [DataType(DataType.Date)]
        [Required]
        public string EndDate { get; set; }

        [Required]
        public State State { get; set; }
        public Guid? WalletId { get; set; }
    }

    public enum State
    {
        Income,
        Expense,
    }
}
