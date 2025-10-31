namespace ExpenseAssistant.Application.Commands.Event
{
    public class CompleteEventCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
