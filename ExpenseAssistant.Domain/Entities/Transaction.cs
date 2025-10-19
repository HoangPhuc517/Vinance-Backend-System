using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset? TransactionDate { get; set; }
        public byte[]? Invoice { get; set; }
        public string? InvoiceContentType { get; set; }
        public bool IsEvent { get; set; } = false;

        public Guid UserId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? SavingGoalId { get; set; }

        public User User { get; set; } = null!;
        public SavingGoal? SavingGoal { get; set;}
    }
}
