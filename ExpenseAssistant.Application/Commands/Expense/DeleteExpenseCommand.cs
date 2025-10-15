namespace ExpenseAssistant.Application.Commands.Expense
{
    public class DeleteExpenseCommand : IRequest<bool>
    {
        public Guid ExpenseId { get; set; }
        public DeleteExpenseCommand(Guid expenseId)
        {
            ExpenseId = expenseId;
        }
    }
}
