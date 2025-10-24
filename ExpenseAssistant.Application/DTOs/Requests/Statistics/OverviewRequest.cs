namespace ExpenseAssistant.Application.DTOs.Requests.Statistics
{
    //[DateRange(nameof(StartDate), nameof(EndDate))]
    public class OverviewRequest
    {
        [DataType(DataType.Date)]
        public DateTimeOffset StartDate { get; set; }
        [DataType(DataType.Date)]
        public DateTimeOffset EndDate { get; set; }
    }
}
