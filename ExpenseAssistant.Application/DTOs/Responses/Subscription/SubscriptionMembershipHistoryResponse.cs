namespace ExpenseAssistant.Application.DTOs.Responses.Subscription
{
    public class SubscriptionMembershipHistoryResponse
    {
        public SubscriptionInfo Subscription { get; set; } = null!;
    }

    public class SubscriptionInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public string? Description { get; set; }
        public List<MembershipHistoryItem> Memberships { get; set; } = new List<MembershipHistoryItem>();
    }

    public class MembershipHistoryItem
    {
        public Guid Id { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public string Source { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int OcrUsageCount { get; set; }
        public int BudgetUsageCount { get; set; }
        public int SavingGoalUsageCount { get; set; }
        public int CategoryUsageCount { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
    }
}

