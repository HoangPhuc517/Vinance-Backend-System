namespace ExpenseAssistant.Application.Commands.EventMember
{
    public class OutEventGroupCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
