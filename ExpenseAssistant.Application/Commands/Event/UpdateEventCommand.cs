namespace ExpenseAssistant.Application.Commands.Event
{
    public class UpdateEventCommand : IRequest<GetEventDetailResponse>
    {
        public Guid Id { get; set; }
        public EventRequest UpdateEventRequest { get; set; }

        public UpdateEventCommand(Guid id, EventRequest updateEventRequest)
        {
            Id = id;
            UpdateEventRequest = updateEventRequest;
        }
    }
}
