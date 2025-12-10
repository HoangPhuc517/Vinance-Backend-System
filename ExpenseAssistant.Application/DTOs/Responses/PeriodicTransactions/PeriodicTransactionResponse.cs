namespace ExpenseAssistant.Application.DTOs.Responses.PeriodicTransactions
{
    public class PeriodicTransactionResponse
    {
        public Guid Id { get; set; }
        public string Note { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public string TypeOfPeriod { get; set; } = string.Empty;
        public int NumberOfPeriods { get; set; }
        public List<DayOfWeek> DayOfWeeks { get; set; } = new List<DayOfWeek>();
        public DateTimeOffset? EndDate { get; set; }
        public int? NumberOfRepetitions { get; set; }
        public int CurrentRepetitionCount { get; set; } = 0;
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public CategoryInfo Category { get; set; } = new CategoryInfo();
    }
}
