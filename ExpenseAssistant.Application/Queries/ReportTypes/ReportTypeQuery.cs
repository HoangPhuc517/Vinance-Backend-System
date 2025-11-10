namespace ExpenseAssistant.Application.Queries.ReportTypes
{
    public class ReportTypeQuery : IRequest<BasePaginatedList<ReportTypeResponse>>
    {
        public GetReportTypeRequest GetReportTypeRequest {  get; set; }
        public ReportTypeQuery(GetReportTypeRequest getReportTypeRequest)
        {
            GetReportTypeRequest = getReportTypeRequest;
        }
    }
}
