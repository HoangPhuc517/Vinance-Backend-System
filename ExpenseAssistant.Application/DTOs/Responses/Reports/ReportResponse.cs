namespace ExpenseAssistant.Application.DTOs.Responses.Reports
{
    public class ReportResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset DateTime { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Attachment { get; set; }
        public string? Reply { get; set; }
        public DateTimeOffset? ReplyDate { get; set; }
        public string Status { get; set; }
        public UserReportResponse User { get; set; } = new UserReportResponse();
        public ReportTypeResponse ReportType { get; set; } = new ReportTypeResponse();
    }

    public class UserReportResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
    }
}
