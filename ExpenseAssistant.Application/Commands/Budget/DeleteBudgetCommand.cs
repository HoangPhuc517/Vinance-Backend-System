namespace ExpenseAssistant.Application.Commands.Budget
{
    public class DeleteBudgetCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
