using ExpenseAssistant.Application.DTOs.Requests.Expense;
using ExpenseAssistant.Application.DTOs.Responses.Expense;

namespace ExpenseAssistant.Application.Queries.Expense
{
    public class ExpenseListQuery : IRequest<BasePaginatedList<ExpenseResponse>>
    {
        public ExpenseRequest expenseRequest { get; set; }
        public ExpenseListQuery(ExpenseRequest expenseRequest)
        {
            this.expenseRequest = expenseRequest;
        }
    }
}
