

namespace ExpenseAssistant.Application.Commands.ReportTypes
{
    public class CreateReportTypeCommand : IRequest<Guid>
    {
        public ReportTypeRequest reportTypeRequest { get; set; }
        public CreateReportTypeCommand(ReportTypeRequest reportTypeRequest)
        {
            this.reportTypeRequest = reportTypeRequest;
        }
    }
}
