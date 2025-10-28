using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset? TransactionDate { get; set; }

        public Guid UserId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? SavingGoalId { get; set; }
        public Guid? EventId { get; set; }

        public User User { get; set; } = null!;
        public SavingGoal? SavingGoal { get; set;}
        public Event? Event { get; set; }
        }
}
