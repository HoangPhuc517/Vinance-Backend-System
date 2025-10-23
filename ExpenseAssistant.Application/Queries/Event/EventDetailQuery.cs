using ExpenseAssistant.Application.DTOs.Responses.Event;

namespace ExpenseAssistant.Application.Queries.Event
{
    public class EventDetailQuery : IRequest<GetEventDetailResponse>
    {
        public Guid Id { get; set; }
        public EventDetailQuery(Guid id)
        {
            Id = id;
        }
    }
}
