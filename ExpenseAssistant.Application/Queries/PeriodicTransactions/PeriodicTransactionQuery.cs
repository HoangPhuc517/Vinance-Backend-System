namespace ExpenseAssistant.Application.Queries.PeriodicTransactions
{
    public class PeriodicTransactionQuery : IRequest<BasePaginatedList<PeriodicTransactionResponse>>
    {
        public GetPeriodicTransactionRequest QueryParameters { get; set; }
        public PeriodicTransactionQuery(GetPeriodicTransactionRequest queryParameters)
        {
            QueryParameters = queryParameters;
        }
    }
}
