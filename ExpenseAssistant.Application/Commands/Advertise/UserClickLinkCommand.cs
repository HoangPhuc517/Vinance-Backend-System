namespace ExpenseAssistant.Application.Commands.Advertise
{
    public class UserClickLinkCommand(Guid id) : IRequest<string>
    {
        public Guid Id => id;
    }
}
