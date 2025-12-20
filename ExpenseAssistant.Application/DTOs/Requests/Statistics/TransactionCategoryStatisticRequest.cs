namespace ExpenseAssistant.Application.DTOs.Requests.Statistics
{
    public class TransactionCategoryStatisticRequest
    {
        public Guid? CategoryId { get; set; }

        [DataType(DataType.Date)]
        [Required]
        public string? StartDate { get; set; } = null;
        [DataType(DataType.Date)]
        [Required]
        public string? EndDate { get; set; } = null;

        [Required]
        public PeriodType PeriodType { get; set; }
        public Guid? WalletId { get; set; }
    }
}
