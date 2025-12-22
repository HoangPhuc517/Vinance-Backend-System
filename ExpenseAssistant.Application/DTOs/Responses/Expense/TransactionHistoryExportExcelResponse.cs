namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
    public class TransactionHistoryExportExcelResponse
    {
        public WalletExcel Wallet { get; set; } = new WalletExcel();
        public TransactionHistoryExcel TransactionHistory { get; set; } = new TransactionHistoryExcel();
    }

    public class CategoryInfoExcel
    {
        public string Name { get; set; } = null!;
        public string? Icon { get; set; }
        public string? Type { get; set; }
    }

    public class TransactionHistoryExcel
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public CategoryInfo CategoryInfo { get; set; } = new CategoryInfo();
    }

    public class WalletExcel
    {
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 0;
        public string WalletTypeName { get; set; }
        public BankExcel Bank { get; set; } = new BankExcel();
    }
    public class BankExcel
    {
        public string? Icon { get; set; }   
        public string BankName { get; set; } = string.Empty;
        public string BankNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
    }
}
