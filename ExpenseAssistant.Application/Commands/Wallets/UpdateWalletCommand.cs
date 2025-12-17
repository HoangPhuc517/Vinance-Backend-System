namespace ExpenseAssistant.Application.Commands.Wallets
{
    public class UpdateWalletCommand : IRequest
    {
        public Guid Id { get; set; }
        public UpdateWalletRequest WalletRequest { get; set; }
        public UpdateWalletCommand(Guid id, UpdateWalletRequest walletRequest)
        {
            Id = id;
            WalletRequest = walletRequest;
        }
    }
}
