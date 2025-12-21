namespace ExpenseAssistant.Application.DTOs.Responses.Wallets
{
    public class WalletResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public decimal Balance { get; set; } = 0;
        public WalletTypeResponse WalletType { get; set; }
        public BankWalletResponse? Bank { get; set; }
    }

    public class BankWalletResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string? Icon { get; set; }
        public string? Logo { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string FullBankName { get; set; } = string.Empty;
        public string BankNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
    }
}
