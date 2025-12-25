namespace ExpenseAssistant.Application.DTOs.Responses.Event
{
    public class GetEventDetailResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public decimal AmountUsed { get; set; }
        public string? Note { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsOwner { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public List<TransactionDateGroup> TransactionGroups { get; set; } = new();
    }

    public class TransactionDateGroup
    {
        public DateTimeOffset TransactionDate { get; set; }
        public List<EventTransaction> Transactions { get; set; } = new();
    }

    public class EventTransaction
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string? FullName { get; set; }
        public string? AvatarUrl { get; set; }
        public CategoryInfo Category { get; set; } = null!;
        public WalletResponse Wallet { get; set; } = null!;
    } 
}
