namespace ExpenseAssistant.Application.Commands.Event
{
    public class UpdateEventCommand(Guid id, EventRequest updateEventRequest, bool isDelete) : IRequest<bool>
    {
        public Guid Id => id;  
        public EventRequest UpdateEventRequest => updateEventRequest;
        public bool IsDelete => isDelete;
    }
}
