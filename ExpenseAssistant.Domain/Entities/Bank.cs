using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Bank : BaseEntity
    {
        public string? Icon { get; set; }
        public string? Logo { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string FullBankName { get; set; } = string.Empty;
        public string BankNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
        public decimal Accumulated { get; set; }
        public string? SubNumber { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;

        public Guid UserId { get; set; }

        public User User { get; set; } = null!;
        public Wallet Wallet { get; set; } = new Wallet();
    }
}

