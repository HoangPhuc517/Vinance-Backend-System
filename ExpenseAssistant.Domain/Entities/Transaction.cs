using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Events;

namespace ExpenseAssistant.Domain.Entities
{
	public class Transaction : BaseEntity
	{
		public string? Note { get; set; }
		public decimal Amount { get; set; }
		public DateTimeOffset TransactionDate { get; set; }

		public Guid UserId { get; set; }
		public Guid CategoryId { get; set; }
		public Guid? SavingGoalId { get; set; }
		public Guid? EventId { get; set; }
		public Guid? DebtId { get; set; }
		public Guid WalletId { get; set; }

        public User User { get; set; } = null!;
		public SavingGoal? SavingGoal { get; set; }
		public Event? Event { get; set; }
		public Invoice? Invoice { get; set; }
		public Debt? Debt { get; set; }
		public Wallet Wallet { get; set; }

        public void MarkCreated()
        {
            AddDomainEvent(new TransactionCreatedEvent(this.CategoryId, this.UserId, this.Amount, this.TransactionDate, this.SavingGoalId));
        }

		public void MarkUpdated(decimal oldAmount, DateTimeOffset oldTransactionDate, Guid oldCategoryId)
		{
			AddDomainEvent(new TransactionUpdatedEvent(this.CategoryId, this.UserId, this.Amount, this.TransactionDate, oldAmount, oldTransactionDate, oldCategoryId));
        }
    }
}
