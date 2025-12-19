namespace ExpenseAssistant.Domain.Events
{
    public class TransactionUpdatedEvent : IDomainEvent
    {
        public Guid CategoryId { get; }
        public Guid UserId { get; }
        public decimal Amount { get; }
        public DateTimeOffset TransactionDate { get; }
        public decimal OldAmount { get; }
        public DateTimeOffset OldTransactionDate { get; }
        public Guid OldCategoryId { get; }

        public TransactionUpdatedEvent(Guid categoryId, Guid userId, decimal amount, DateTimeOffset transactionDate, decimal oldAmount, DateTimeOffset oldTransactionDate, Guid oldCategoryId)
        {
            CategoryId = categoryId;
            UserId = userId;
            Amount = amount;
            TransactionDate = transactionDate;
            OldAmount = oldAmount;
            OldTransactionDate = oldTransactionDate;
            OldCategoryId = oldCategoryId;
        }
    }
}
