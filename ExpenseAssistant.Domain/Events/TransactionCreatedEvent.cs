namespace ExpenseAssistant.Domain.Events
{
    public class TransactionCreatedEvent : IDomainEvent
    {
        public Guid CategoryId { get; }
        public Guid UserId { get; }
        public decimal Amount { get; }
        public DateTimeOffset TransactionDate { get; }
        public Guid? SavingGoalId { get; } 

        public TransactionCreatedEvent(Guid categoryId, Guid userId, decimal amount, DateTimeOffset transactionDate, Guid? savingGoalId = null)
        {
            CategoryId = categoryId;
            UserId = userId;
            Amount = amount;
            TransactionDate = transactionDate;
            SavingGoalId = savingGoalId;
        }
    }
}
