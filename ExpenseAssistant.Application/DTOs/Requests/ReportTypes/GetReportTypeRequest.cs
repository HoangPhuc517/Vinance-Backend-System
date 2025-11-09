namespace ExpenseAssistant.Application.DTOs.Requests.ReportTypes
{
    public class GetReportTypeRequest : BaseGetListRequest
    {
        public string? KeyWord { get; set; }
        public bool? OrderByName { get; set; }
    }
}
