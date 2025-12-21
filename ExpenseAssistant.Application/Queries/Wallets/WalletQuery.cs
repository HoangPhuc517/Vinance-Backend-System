namespace ExpenseAssistant.Application.Queries.Wallets
{
    public class WalletQuery : IRequest<List<WalletResponse>>
    {
        public GetWalletRequest Request { get; set; }

        public WalletQuery(GetWalletRequest request)
        {
            Request = request;
        }
    }
}
