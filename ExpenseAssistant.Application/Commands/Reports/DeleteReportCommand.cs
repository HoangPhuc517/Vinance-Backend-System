namespace ExpenseAssistant.Application.Commands.Reports
{
    public class DeleteReportCommand : IRequest
    {
        public Guid ReportId { get; set; }
        public DeleteReportCommand(Guid reportId)
        {
            ReportId = reportId;
        }
    }
}
