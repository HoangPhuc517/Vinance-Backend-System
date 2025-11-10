namespace ExpenseAssistant.Application.Queries.Advertise
{
    public class AdvertiseListQuery(FilterAdvertiseRequest filterAdvertiseRequest) : IRequest<BasePaginatedList<GetAdvertiseListResponse>>
    {
        public FilterAdvertiseRequest FilterAdvertiseRequest => filterAdvertiseRequest;
    }
}
