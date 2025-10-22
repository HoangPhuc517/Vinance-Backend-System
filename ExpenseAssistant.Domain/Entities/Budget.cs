using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.Budget;

namespace ExpenseAssistant.Domain.Entities
{
    public class Budget : BaseEntity
    {
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountUsed { get; set; } = 0;
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string Status { get; set; } = BudgetStatus.Active.ToString();

        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }

        public User User { get; set; }
    }
}
