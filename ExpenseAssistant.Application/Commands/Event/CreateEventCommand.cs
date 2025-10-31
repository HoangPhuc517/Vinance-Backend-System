namespace ExpenseAssistant.Application.Commands.Event
{
    public class CreateEventCommand(EventRequest createEventRequest) : IRequest<Guid>
    {
        public EventRequest CreateEventRequest => createEventRequest;
    }
}
