namespace ExpenseAssistant.Application.DTOs.Responses.Expense
{
    public class ExpenseResponse
    {
        public Guid Id { get; set; }
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public Guid? DebtId { get; set; }
        public CategoryInfo Category { get; set; } = new CategoryInfo();
        public WalletResponse Wallet { get; set; } = null!;
    }

    public class CategoryInfo
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Name { get; set; } = null!;
        public string? Icon { get; set; }
        public string? Type { get; set; }
    }

    public class ExpenseListResponse
    {
        public DateTimeOffset TransactionDate { get; set; }
        public IList<ExpenseResponse> Expenses { get; set; } = new List<ExpenseResponse>();
    }

    public class ExpenseListEntityResponse
    {
        public DateTimeOffset TransactionDate { get; set; }
        public IList<Transaction> Expenses { get; set; } = new List<Transaction>();
    }

    public class OverviewTransactionReponse
    {
        public decimal TotalIn { get; set; } = 0;
        public decimal TotalOut { get; set;} = 0;
        public decimal Balance { get; set; } = 0;
        public BasePaginatedList<ExpenseListResponse> PaginatedTransactionList { get; set; } = new();
    }
}
