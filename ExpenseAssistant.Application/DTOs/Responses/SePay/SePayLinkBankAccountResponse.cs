namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SePayLinkBankAccountResponse
    {
        public Guid BankId { get; set; }
        public int BankAccountId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
        public decimal Accumulated { get; set; }
        public string? SubNumber { get; set; }
    }
}

