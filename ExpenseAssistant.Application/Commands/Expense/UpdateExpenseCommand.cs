namespace ExpenseAssistant.Application.Commands.Expense
{
    public class UpdateExpenseCommand : IRequest<ExpenseDetailResponse>
    {
        public Guid expenseId;
        public UpdateExpenseRequest updateExpenseRequest { get; set; }
        public UpdateExpenseCommand(UpdateExpenseRequest updateExpenseRequest, Guid expenseId)
        {
            this.updateExpenseRequest = updateExpenseRequest;
            this.expenseId = expenseId;
        }
    }
}
