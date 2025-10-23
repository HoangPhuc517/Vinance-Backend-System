namespace ExpenseAssistant.Application.Commands.Budget
{
    public class UpdateBudgetCommand : IRequest<GetBudgetDetailResponse>
    {
        public Guid Id { get; set; }
        public BudgetRequest UpdateBudgetRequest { get; set; }
        public UpdateBudgetCommand(Guid id, BudgetRequest updateBudgetRequest)
        {
            Id = id;
            UpdateBudgetRequest = updateBudgetRequest;
        }
    }
}
