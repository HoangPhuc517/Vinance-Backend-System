namespace ExpenseAssistant.Application.Commands.Budget
{
    public class CreateBudgetCommand : IRequest<Guid>
    {
        public BudgetRequest CreateBudgetRequest { get; set; }
        public bool ForceReplace { get; set; } = false;

        public CreateBudgetCommand(BudgetRequest createBudgetRequest, bool forceReplace)
        {
            CreateBudgetRequest = createBudgetRequest;
            ForceReplace = forceReplace;
        }
    }
}
