using ExpenseAssistant.Application.DTOs.Requests.Budget;
using System.Globalization;

namespace ExpenseAssistant.Presentation.Examples
{
    public class CreateBudgetExample : IExamplesProvider<CreateBudgetRequest>
    {
        public CreateBudgetRequest GetExamples()
        {
            return new CreateBudgetRequest
            {
                Note = "",
                Amount = 2000000,
                StartDate = DateTimeOffset.ParseExact("01/10/2025", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                EndDate = DateTimeOffset.ParseExact("30/10/2025", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                CategoryId = Guid.Parse("d26cd1ce-13e8-43a2-a4b5-db764b1a311b")
            };
        }
    }
}
