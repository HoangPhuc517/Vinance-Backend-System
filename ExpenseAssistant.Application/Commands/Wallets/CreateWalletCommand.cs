namespace ExpenseAssistant.Application.Commands.Wallets
{
    public class CreateWalletCommand : IRequest
    {
        public WalletRequest WalletRequest { get; set; }
        public CreateWalletCommand(WalletRequest walletRequest)
        {
            WalletRequest = walletRequest;
        }
    }
}
