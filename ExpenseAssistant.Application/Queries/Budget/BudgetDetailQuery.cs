namespace ExpenseAssistant.Application.Queries.Budget
{
    public class BudgetDetailQuery(Guid id) : IRequest<GetBudgetDetailResponse>
    {
        public Guid Id => id;   
    }
}
