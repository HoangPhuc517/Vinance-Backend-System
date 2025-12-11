namespace ExpenseAssistant.Application.Queries.Wallets
{
    public class WalletQuery : IRequest<List<WalletResponse>>
    {
        public Guid? Id { get; set; }
        public bool SortByCreatedTimeDesc { get; set; } = false;

        public WalletQuery(Guid? id, bool sortByCreatedTimeDesc)
        {
            Id = id;
            SortByCreatedTimeDesc = sortByCreatedTimeDesc;
        }
    }
}
