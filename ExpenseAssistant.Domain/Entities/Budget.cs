using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class Budget : BaseEntity
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountUsed { get; set; } = 0;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }

        public User User { get; set; }
    }
}
