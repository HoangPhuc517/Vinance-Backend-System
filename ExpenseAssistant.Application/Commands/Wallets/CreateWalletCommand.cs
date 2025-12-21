namespace ExpenseAssistant.Application.Commands.Wallets
{
    public class CreateWalletCommand : IRequest
    {
        public CreateWalletRquest WalletRequest { get; set; }
        public CreateWalletCommand(CreateWalletRquest walletRequest)
        {
            WalletRequest = walletRequest;
        }
    }
}
