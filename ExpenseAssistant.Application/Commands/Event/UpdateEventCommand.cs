namespace ExpenseAssistant.Application.Commands.Event
{
    public class UpdateEventCommand(Guid id, EventRequest updateEventRequest) : IRequest<bool>
    {
        public Guid Id => id;  
        public EventRequest UpdateEventRequest => updateEventRequest;
    }
}
