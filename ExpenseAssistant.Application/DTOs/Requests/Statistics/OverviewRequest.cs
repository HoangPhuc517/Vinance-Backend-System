namespace ExpenseAssistant.Application.DTOs.Requests.Statistics
{
    public class OverviewRequest
    {
        [DataType(DataType.Date)]
        [Required]
        public string? StartDate { get; set; } = null;
        [DataType(DataType.Date)]
        [Required]
        public string? EndDate { get; set; } = null ;

        [Required]
        public PeriodType PeriodType { get; set; }
        public Guid? WalletId { get; set; }
    }


    public enum PeriodType
    {
        Daily,
        Weekly,
        Monthly
    }
}
