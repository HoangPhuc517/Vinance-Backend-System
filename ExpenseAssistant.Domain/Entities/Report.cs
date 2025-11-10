using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.Report;

namespace ExpenseAssistant.Domain.Entities
{
    public class Report : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Attachment { get; set; }
        public string? Reply { get; set; }
        public DateTimeOffset? ReplyDate { get; set; }
        public string Status { get; set; } = ReportStatus.Pending.ToString();

        public Guid UserId { get; set; }
        public Guid ReportTypeId { get; set; }

        public User User { get; set; } = null!;
        public ReportType ReportType { get; set; } = null!;
    }
}
