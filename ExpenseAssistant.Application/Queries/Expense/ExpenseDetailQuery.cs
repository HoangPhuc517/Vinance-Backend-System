using ExpenseAssistant.Application.DTOs.Responses.Expense;

namespace ExpenseAssistant.Application.Queries.Expense
{
    public class ExpenseDetailQuery : IRequest<ExpenseDetailResponse>
    {
        public Guid expenseId;
        public ExpenseDetailQuery(Guid expenseId)
        {
            this.expenseId = expenseId;
        }
    }
}
