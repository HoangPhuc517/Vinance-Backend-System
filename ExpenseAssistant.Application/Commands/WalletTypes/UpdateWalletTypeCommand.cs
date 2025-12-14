namespace ExpenseAssistant.Application.Commands.WalletTypes
{
    public class UpdateWalletTypeCommand : IRequest
    {
        public Guid Id { get; set; }
        public WalletTypeRequest WalletTypeRequest { get; set; }
        public UpdateWalletTypeCommand(Guid id, WalletTypeRequest walletTypeRequest)
        {
            Id = id;
            WalletTypeRequest = walletTypeRequest;
        }
    }
}
