namespace ExpenseAssistant.Application.Commands.Budget
{
    public class DeleteBudgetCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public DeleteBudgetCommand(Guid id)
        {
            Id = id;
        }
    }
}
