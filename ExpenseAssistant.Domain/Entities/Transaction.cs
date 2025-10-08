using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Invoice { get; set; }
        public bool IsEvent { get; set; } = false;

        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }

        public User User { get; set; } = null!;
    }
}
