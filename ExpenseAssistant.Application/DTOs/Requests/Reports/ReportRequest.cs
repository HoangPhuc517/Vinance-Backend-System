using ExpenseAssistant.Domain.Enums.Report;

namespace ExpenseAssistant.Application.DTOs.Requests.Reports
{
    public class ReportRequest
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public IFormFile? AttachmentFile { get; set; }

        [Required]
        public Guid ReportTypeId { get; set; }
    }
}
