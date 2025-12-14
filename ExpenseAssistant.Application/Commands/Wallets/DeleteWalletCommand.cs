namespace ExpenseAssistant.Application.Commands.Wallets
{
    public class DeleteWalletCommand : IRequest
    {
        public Guid WalletId { get; set; }
        public DeleteWalletCommand(Guid walletId)
        {
            WalletId = walletId;
        }
    }
}
