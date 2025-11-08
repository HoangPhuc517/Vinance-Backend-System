namespace ExpenseAssistant.Application.Commands.Reports
{
    public class CreateReportCommand : IRequest<Guid>
    {
        public ReportRequest CreateReportRequest { get; set; }
        public CreateReportCommand(ReportRequest createReportRequest)
        {
            CreateReportRequest = createReportRequest;
        }
    }
}
