using ExpenseAssistant.Application.DTOs.Requests.Event;
using ExpenseAssistant.Application.DTOs.Responses.Event;

namespace ExpenseAssistant.Application.Queries.Event
{
    public class EventListQuery : IRequest<BasePaginatedList<GetEventResponse>>
    {
        public GetEventListRequest GetEventListRequest { get; set; }
        public EventListQuery(GetEventListRequest getEventListRequest)
        {
            GetEventListRequest = getEventListRequest;
        }
    }
}
