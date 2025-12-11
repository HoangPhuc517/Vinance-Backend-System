namespace ExpenseAssistant.Application.Commands.Wallets
{
    public class UpdateWalletCommand : IRequest
    {
        public Guid Id { get; set; }
        public WalletRequest WalletRequest { get; set; }
        public UpdateWalletCommand(Guid id, WalletRequest walletRequest)
        {
            Id = id;
            WalletRequest = walletRequest;
        }
    }
}
