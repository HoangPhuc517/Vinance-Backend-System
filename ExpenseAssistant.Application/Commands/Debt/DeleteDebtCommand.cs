namespace ExpenseAssistant.Application.Commands.Debt
{
    public class DeleteDebtCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
