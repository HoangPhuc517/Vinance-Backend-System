namespace ExpenseAssistant.Application.Queries.Budget
{
    public class BudgetDetailQuery : IRequest<GetBudgetDetailResponse>
    {
        public Guid Id { get; set; }

        public BudgetDetailQuery(Guid id)
        {
            Id = id;
        }
    }
}
