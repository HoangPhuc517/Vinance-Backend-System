namespace ExpenseAssistant.Application.Commands.Budget
{
    public class UpdateBudgetCommand : IRequest<GetBudgetDetailResponse>
    {
        public Guid Id { get; set; }
        public UpdateBudgetRequest UpdateBudgetRequest { get; set; }
        public UpdateBudgetCommand(Guid id, UpdateBudgetRequest updateBudgetRequest)
        {
            Id = id;
            UpdateBudgetRequest = updateBudgetRequest;
        }
    }
}
