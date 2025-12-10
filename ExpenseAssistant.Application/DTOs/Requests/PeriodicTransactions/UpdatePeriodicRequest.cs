using ExpenseAssistant.Domain.Enums.PreiodicTransactions;

namespace ExpenseAssistant.Application.DTOs.Requests.PeriodicTransactions
{
    public class UpdatePeriodicRequest
    {
        public string? Note { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [FutureDate]
        public string StartDate { get; set; }

        [Required]
        public string TransactionDate { get; set; }

        [Required]
        public TypeOfPeriodEnum TypeOfPeriod { get; set; }

        [Required]
        public int NumberOfPeriods { get; set; }

        public List<DayOfWeek> DayOfWeeks { get; set; } = new List<DayOfWeek>();

        [FutureDate]
        public string? EndDate { get; set; }

        public int? NumberOfRepetitions { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}
