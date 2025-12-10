namespace ExpenseAssistant.Application.DTOs.Responses.Debt
{
    public class GetDebtDetailResponse
    {
        public Guid Id { get; set; }
        public string Owner { get; set; } = null!;
        public string? Note { get; set; } 
        public decimal Amount { get; set; }
        public decimal? Remain { get; set; }
        public bool? IsPaid { get; set; }
        public string Type { get; set; } = null!;
        public DateTimeOffset? EstimateDate { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public CategoryInfo Category { get; set; } = null!;
    }
}
