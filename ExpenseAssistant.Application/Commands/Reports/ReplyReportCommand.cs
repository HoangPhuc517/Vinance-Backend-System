namespace ExpenseAssistant.Application.Commands.Reports
{
    public class ReplyReportCommand : IRequest
    {
        public ReplyReportRequest ReplyReportRequest { get; set; }
        public ReplyReportCommand(ReplyReportRequest replyReportRequest)
        {
            ReplyReportRequest = replyReportRequest;
        }
    }
}
