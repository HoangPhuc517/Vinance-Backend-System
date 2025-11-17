namespace ExpenseAssistant.Application.Queries.Expense
{
    public class ExpenseListQuery : IRequest<OverviewTransactionReponse>
    {
        public ExpenseRequest expenseRequest { get; set; }
        public ExpenseListQuery(ExpenseRequest expenseRequest)
        {
            this.expenseRequest = expenseRequest;
        }
    }
}
