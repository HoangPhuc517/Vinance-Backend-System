namespace ExpenseAssistant.Application.Commands.Budget
{
    public class CreateBudgetCommand(BudgetRequest createBudgetRequest, bool forceReplace) : IRequest<Guid>
    {
        public BudgetRequest CreateBudgetRequest => createBudgetRequest;
        public bool ForceReplace => forceReplace;
    }
}
