namespace ExpenseAssistant.Application.Commands.EventMember
{
    public class JoinEventCommand(Guid id) : IRequest<Guid>
    {
        public Guid Id => id;
    }
}
