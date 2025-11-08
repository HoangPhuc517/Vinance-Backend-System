namespace ExpenseAssistant.Application.DTOs.Requests.Reports
{
    public class GetReportRequest : BaseGetListRequest
    {
        public string? Keyword { get; set; }
        public Guid? UserId { get; set; }
        public Guid? ReportTypeId { get; set; }
        public Guid? ReportId { get; set; }
        public bool? IsReply { get; set; }
        public ReportStatus? Status { get; set; }
        public bool? OrderByDateDesc { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
