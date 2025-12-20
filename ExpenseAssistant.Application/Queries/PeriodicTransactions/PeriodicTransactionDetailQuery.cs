namespace ExpenseAssistant.Application.Queries.PeriodicTransactions
{
    public class PeriodicTransactionDetailQuery : IRequest<PeriodicTransactionResponse>
    {
        public Guid Id { get; set; }
        public PeriodicTransactionDetailQuery(Guid id)
        {
            Id = id;
        }
    }
}
