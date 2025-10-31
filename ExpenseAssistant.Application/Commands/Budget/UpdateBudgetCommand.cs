namespace ExpenseAssistant.Application.Commands.Budget
{
    public class UpdateBudgetCommand(Guid id, BudgetRequest updateBudgetRequest) : IRequest<bool>
    {
        public Guid Id => id;
        public BudgetRequest UpdateBudgetRequest => updateBudgetRequest;
    }
}

