namespace ExpenseAssistant.Application.Commands.Reports
{
    public class DeleteAttachmentReportCommand : IRequest
    {
        public Guid ReportId { get; set; }
        public DeleteAttachmentReportCommand(Guid reportId)
        {
            ReportId = reportId;
        }
    }
}
