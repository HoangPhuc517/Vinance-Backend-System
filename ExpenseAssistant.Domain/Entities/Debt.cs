using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Debt : BaseEntity
    {
        public string Owner { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;
        public decimal Remain { get; set; } = 0;
        public DateTimeOffset? EstimateDate { get; set; }
        public bool IsPaid { get; set; }
        public Guid TransactionId { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
