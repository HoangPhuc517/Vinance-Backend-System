using ExpenseAssistant.Application.DTOs.Requests.Expense;

namespace ExpenseAssistant.Presentation.Examples
{
    public class CreateExpenseExample : IExamplesProvider<CreateExpenseRequest>
    {
        public CreateExpenseRequest GetExamples()
        {
            return new CreateExpenseRequest
            {
                Note = "Hello world, this is the fist note.",
                Amount = 100000,
                TransactionDate = "11/02/2024",
                CategoryId = Guid.Parse("a3b4c5d6-e7f8-4901-467e-def012345678")
            };
        }
    }
}
