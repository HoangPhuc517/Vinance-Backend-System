using ExpenseAssistant.Application.DTOs.Requests.Event;

namespace ExpenseAssistant.Application.Commands.Event
{
    public class CreateEventCommand : IRequest<Guid>
    {
        public EventRequest CreateEventRequest { get; set; }

        public CreateEventCommand(EventRequest createEventRequest)
        {
            CreateEventRequest = createEventRequest;
        }
    }
}
