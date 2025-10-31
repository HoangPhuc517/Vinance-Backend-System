namespace ExpenseAssistant.Application.Commands.Event
{
    public class DeleteEventCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
