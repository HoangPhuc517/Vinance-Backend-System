namespace ExpenseAssistant.Application.Commands.ReportTypes
{
    public class DeleteReportTypeCommand : IRequest
    {
        public Guid Id { get; set; }
        public DeleteReportTypeCommand(Guid id)
        {
            Id = id;
        }
    }
}
