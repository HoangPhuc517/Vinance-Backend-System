using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Membership : BaseEntity
    {
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public bool IsAutoRenew { get; set; } = false;
        public string Source { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int OcrUsageCount { get; set; } = 0;
        public int BudgetUsageCount { get; set; } = 0;
        public int SavingGoalUsageCount { get; set; } = 0;
        public int CategoryUsageCount { get; set; } = 0;

        public Guid UserId { get; set; }
        public Guid SubscriptionId { get; set; }

        public User User { get; set; } = null!;
        public Subscription Subscription { get; set; } = null!;
    }
}
