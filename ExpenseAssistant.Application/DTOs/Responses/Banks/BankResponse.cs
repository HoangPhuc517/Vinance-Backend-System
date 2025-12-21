namespace ExpenseAssistant.Application.DTOs.Responses.Banks
{
    public class BankResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string? Icon { get; set; }
        public string? Logo { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string FullBankName { get; set; } = string.Empty;
        public string BankNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
        public decimal Accumulated { get; set; }
        public string? SubNumber { get; set; }
        public bool IsLinked { get; set; }
    }
}

