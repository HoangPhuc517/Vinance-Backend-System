using ExpenseAssistant.Application.DTOs.Responses.Reports;

namespace ExpenseAssistant.Application.Queries.Reports
{
    public class ReportQuery : IRequest<BasePaginatedList<ReportResponse>>
    {
        public GetReportRequest GetReportRequest { get; set; }
        public ReportQuery(GetReportRequest getReportRequest)
        {
            GetReportRequest = getReportRequest;
        }
    }
}
