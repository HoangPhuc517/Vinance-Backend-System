namespace ExpenseAssistant.Application.Commands.Expense
{
    public class CreateExpenseCommand : IRequest<Guid>
    {
        public CreateExpenseRequest createExpenseRequest { get; set; }
        public CreateExpenseCommand(CreateExpenseRequest createExpenseRequest)
        {
            this.createExpenseRequest = createExpenseRequest;
        }
    }
}
