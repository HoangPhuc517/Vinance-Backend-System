namespace ExpenseAssistant.Application.DTOs.Requests.Reports
{
    public class ReplyReportRequest
    {
        [Required]
        public Guid ReportId { get; set; }
        [Required]
        public string ReplyContent { get; set; }
        [Required]
        public ReplyStatus Status { get; set; }
    }

    public enum ReplyStatus
    {
        Approved,
        Rejected
    }
}
