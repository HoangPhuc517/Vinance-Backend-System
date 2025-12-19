namespace ExpenseAssistant.Application.Queries.Event
{
    public class EventActiveByDateQuery(string transactionDate) : IRequest<List<GetEventResponse>>
    {
        public string TransactionDate => transactionDate;
    }
}
