using ExpenseAssistant.Application.DTOs.Requests.Expense;

namespace ExpenseAssistant.Application.Commands.Expense
{
    public class CreateExpenseCommand : IRequest<Guid>
    {
        public CreateExpenseRequest createExpenseRequest;
        public CreateExpenseCommand(CreateExpenseRequest createExpenseRequest)
        {
            this.createExpenseRequest = createExpenseRequest;
        }
    }
}
