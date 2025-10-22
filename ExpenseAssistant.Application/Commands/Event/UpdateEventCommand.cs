using ExpenseAssistant.Application.DTOs.Requests.Event;
using ExpenseAssistant.Application.DTOs.Responses.Event;

namespace ExpenseAssistant.Application.Commands.Event
{
    public class UpdateEventCommand : IRequest<GetEventDetailResponse>
    {
        public Guid Id { get; set; }
        public UpdateEventRequest UpdateEventRequest { get; set; }

        public UpdateEventCommand(Guid id, UpdateEventRequest updateEventRequest)
        {
            Id = id;
            UpdateEventRequest = updateEventRequest;
        }
    }
}
