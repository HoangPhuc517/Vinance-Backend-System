namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class OverviewResponse
    {
        public decimal IncomeTotal { get; set; }
        public decimal ExpenseTotal { get; set; }
        public List<DataOfWeek> DataOfWeeks { get; set; } = new List<DataOfWeek>();
    }

    public class DataOfWeek
    {
        public int Index { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
    }
}
