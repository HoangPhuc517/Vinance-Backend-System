namespace ExpenseAssistant.Application.Queries.Budget
{
    public class BudgetListQuery : IRequest<GetListBudgetResponse>
    {
        public GetListBudgetRequest GetListBudgetRequest { get; set; }
        public BudgetListQuery(GetListBudgetRequest getListBudgetRequest) 
        {
            GetListBudgetRequest = getListBudgetRequest;
        }
    }
}
