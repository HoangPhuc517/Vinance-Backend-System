namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class OverviewResponse
    {
        public decimal IncomeTotal { get; set; }
        public decimal ExpenseTotal { get; set; }
        public decimal MaxIncome { get; set; }
        public decimal MaxExpense { get; set; }
        public List<Period> Periods { get; set; } = new List<Period>();
    }

    public class Period
    {
        public int Index { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
    }
}
