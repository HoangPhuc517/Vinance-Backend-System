using ExpenseAssistant.Application.DTOs.Responses.Event;

namespace ExpenseAssistant.Application.Commands.Event
{
    public class CompleteEventCommand : IRequest<GetEventDetailResponse>
    {
        public Guid Id { get; set; }
        public CompleteEventCommand(Guid id)
        {
            Id = id;
        }
    }
}
