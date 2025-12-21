using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Domain.Entities
{
    public class SavingGoal : BaseEntity
    {
        public decimal TargetAmount { get; set; }
        public decimal AmountAvailable { get; set; } = 0;
        public string? Note { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public DateTimeOffset? CompleteDate { get; set; }
        public string Status { get; set; } = SavingGoalStatus.Active.ToString();

        // Foreign Keys
        public Guid UserId { get; set; }
        public Guid WalletId { get; set; }
        public Guid SavingTypeId { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public SavingType SavingType { get; set; } = null!;
        public Wallet Wallet { get; set; } = null!;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
		
	}
}
