namespace ExpenseAssistant.Application.DTOs.Requests.Wallets
{
    public class WalletRequest
    {
        public string Name { get; set; }
        public Guid WalletTypeId { get; set; }
        public Guid? BankId { get; set; }
    }
}
