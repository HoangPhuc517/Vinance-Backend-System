namespace ExpenseAssistant.Application.DTOs.Responses.Debt
{
    public class GetListDebtResponse
    {
        public decimal? TotalAmount { get; set; }
        public BasePaginatedList<DebtItem> Debts { get; set; } = new();
    }

    public class DebtItem
    {
        public Guid Id { get; set; }
        public string Owner { get; set; } = null!;
        public decimal Amount { get; set; }
        public decimal Remain { get; set; }
        public bool IsPaid { get; set; }
        public string Type { get; set; } = null!;
        public DateTimeOffset CreatedTime { get; set; }
    }
}
