namespace ExpenseAssistant.Application.Queries.Statistic.Categories
{
    public class TransactionStateStatisticQuery : IRequest<TransactionStateResponse>
    {
        public TransactionStateRequest Request { get; set; }
        public TransactionStateStatisticQuery(TransactionStateRequest transactionStateRequest)
        {
            Request = transactionStateRequest;
        }
    }
}
