namespace ExpenseAssistant.Application.Commands.Reports
{
    public class UpdateReportCommand : IRequest
    {
        public Guid Id { get; set; }
        public ReportRequest UpdateReportRequest { get; set; }
        public UpdateReportCommand(Guid id, ReportRequest updateReportRequest)
        {
            Id = id;
            UpdateReportRequest = updateReportRequest;
        }
    }
}
