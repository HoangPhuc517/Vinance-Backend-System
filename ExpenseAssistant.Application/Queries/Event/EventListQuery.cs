namespace ExpenseAssistant.Application.Queries.Event
{
    public class EventListQuery(GetEventListRequest getEventListRequest) : IRequest<BasePaginatedList<GetEventResponse>>
    {
        public GetEventListRequest GetEventListRequest => getEventListRequest;
    }
}
