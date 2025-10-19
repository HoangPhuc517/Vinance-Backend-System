namespace ExpenseAssistant.Application.Commands.Budget
{
    public class CreateBudgetCommand : IRequest<Guid>
    {
        public CreateBudgetRequest CreateBudgetRequest { get; set; }
        public bool ForceReplace { get; set; } = false;

        public CreateBudgetCommand(CreateBudgetRequest createBudgetRequest, bool forceReplace)
        {
            CreateBudgetRequest = createBudgetRequest;
            ForceReplace = forceReplace;
        }
    }
}
