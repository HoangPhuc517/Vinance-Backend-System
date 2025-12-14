namespace ExpenseAssistant.Application.Commands.WalletTypes
{
    public class DeleteWalletTypeCommand : IRequest
    {
        public Guid Id { get; set; }
        public DeleteWalletTypeCommand(Guid id)
        {
            Id = id;
        }
    }
}
