using ExpenseAssistant.Application.DTOs.Responses.Event;

namespace ExpenseAssistant.Application.Queries.Event
{
    public class EventDetailQuery(Guid id) : IRequest<GetEventDetailResponse>
    {
        public Guid Id => id;
    }
}
