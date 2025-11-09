namespace ExpenseAssistant.Application.Commands.ReportTypes
{
    public class UpdateReportTypeCommand : IRequest
    {
        public Guid Id { get; set; }
        public ReportTypeRequest reportTypeRequest { get; set; }
        public UpdateReportTypeCommand(Guid id, ReportTypeRequest reportTypeRequest)
        {
            Id = id;
            this.reportTypeRequest = reportTypeRequest;
        }
    }
}
