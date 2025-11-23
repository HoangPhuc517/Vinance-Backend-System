
namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class TransactionBuilder
	{
		private readonly Transaction _transaction;

		public TransactionBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			_transaction = new Transaction
			{
				Note = $"Test Transaction: {Guid.NewGuid}",
				Amount = 100000,
				TransactionDate = now
			};
		}

		public TransactionBuilder WithUserId(Guid userId)
		{
			_transaction.UserId = userId;
			return this;
		}

		public TransactionBuilder WithCategoryId(Guid categoryId)
		{
			_transaction.CategoryId = categoryId;
			return this;
		}

		public TransactionBuilder WithAmount(decimal amount)
		{
			_transaction.Amount = amount;
			return this;
		}

		public TransactionBuilder WithNote(string note)
		{
			_transaction.Note = note;
			return this;
		}

		public TransactionBuilder WithTransactionDate(DateTimeOffset transactionDate)
		{
			_transaction.TransactionDate = transactionDate.ToUniversalTime();
			return this;
		}

		public TransactionBuilder WithSavingGoalId(Guid? savingGoalId)
		{
			_transaction.SavingGoalId = savingGoalId;
			return this;
		}

		public TransactionBuilder WithEventId(Guid? eventId)
		{
			_transaction.EventId = eventId;
			return this;
		}

		public TransactionBuilder WithDebtId(Guid? debtId)
		{
			_transaction.DebtId = debtId;
			return this;
		}

		public Transaction Build() => _transaction;
	}
}

