namespace ExpenseAssistant.Application.Commands.Event
{
    public class UpdateEventCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public EventRequest UpdateEventRequest { get; set; }
        public bool IsDelete { get; set; }

        public UpdateEventCommand(Guid id, EventRequest updateEventRequest, bool isDelete)
        {
            Id = id;
            UpdateEventRequest = updateEventRequest;
            IsDelete = isDelete;
        }
    }
}
