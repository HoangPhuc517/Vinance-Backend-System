namespace ExpenseAssistant.Application.DTOs.Requests.Wallets
{
    public class WalletRequest
    {
        public decimal Balance { get; set; } = 0;
        public Guid WalletTypeId { get; set; }
        public Guid? BankId { get; set; }
    }
}
