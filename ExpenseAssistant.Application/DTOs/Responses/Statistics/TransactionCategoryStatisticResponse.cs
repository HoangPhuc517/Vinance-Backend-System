namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class TransactionCategoryStatisticResponse
    {
        public decimal Total { get; set; } = 0;
        public decimal Average { get; set; } = 0;
        public decimal Max { get; set; }
        public List<PeriodOfTran> Periods { get; set; } = new List<PeriodOfTran>();
    }

    public class PeriodOfTran
    {
        public int Index { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public decimal Total { get; set; } = 0;
    }
}
