namespace ExpenseAssistant.Application.Queries.Statistic.Categories
{
    public class OverviewStatisticQuery : IRequest<OverviewResponse>
    {
        public OverviewRequest Request { get; set; }
        public OverviewStatisticQuery(OverviewRequest request)
        {
            this.Request = request;
        }
    }
}
