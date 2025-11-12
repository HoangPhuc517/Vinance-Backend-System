namespace ExpenseAssistant.Application.DTOs.Responses.AdminStatistic
{
    public class ReportStatisticResponse
    {
        public int TotalReports { get; set; } = 0;
        public int ResolvedReports { get; set; } = 0;
        public int UnresolvedReports { get; set; } = 0;
    }
}
