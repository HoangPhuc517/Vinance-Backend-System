using ExpenseAssistant.Application.DTOs.Requests.Event;

namespace ExpenseAssistant.Application.Commands.Event
{
    public class CreateEventCommand : IRequest<Guid>
    {
        public CreateEventRequest CreateEventRequest { get; set; }

        public CreateEventCommand(CreateEventRequest createEventRequest)
        {
            CreateEventRequest = createEventRequest;
        }
    }
}
