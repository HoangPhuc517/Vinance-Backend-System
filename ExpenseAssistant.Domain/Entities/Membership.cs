using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Membership : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsAutoRenew { get; set; } = false;

        public Guid UserId { get; set; }
        public Guid SubscriptionId { get; set; }

        public User User { get; set; } = null!;
        public Subscription Subscription { get; set; } = null!;
    }
}
