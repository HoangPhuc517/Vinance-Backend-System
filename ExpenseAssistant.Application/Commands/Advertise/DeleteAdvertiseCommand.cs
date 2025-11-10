namespace ExpenseAssistant.Application.Commands.Advertise
{
    public class DeleteAdvertiseCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
