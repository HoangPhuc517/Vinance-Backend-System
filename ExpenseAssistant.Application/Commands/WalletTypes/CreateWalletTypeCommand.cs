namespace ExpenseAssistant.Application.Commands.WalletTypes
{
    public class CreateWalletTypeCommand : IRequest
    {
        public WalletTypeRequest WalletTypeRequest { get; set; }
        public CreateWalletTypeCommand(WalletTypeRequest walletTypeRequest)
        {
            WalletTypeRequest = walletTypeRequest;
        }
    }
}
