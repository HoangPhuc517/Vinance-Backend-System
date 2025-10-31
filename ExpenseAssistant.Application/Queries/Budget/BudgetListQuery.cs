namespace ExpenseAssistant.Application.Queries.Budget
{
    public class BudgetListQuery(GetListBudgetRequest getListBudgetRequest) : IRequest<GetListBudgetResponse>
    {
        public GetListBudgetRequest GetListBudgetRequest => getListBudgetRequest;   
    }
}
