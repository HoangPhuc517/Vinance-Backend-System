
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
				Id = Guid.NewGuid(),
				Note = "Test Transaction",
				Amount = 100000,
				TransactionDate = now,
				CreatedTime = now,
				LastUpdatedTime = now
			};
		}

		public TransactionBuilder WithId(Guid id)
		{
			_transaction.Id = id;
			return this;
		}

		public TransactionBuilder WithUserId(Guid userId)
		{
			_transaction.UserId = userId;
			return this;
		}

		public TransactionBuilder WithUser(User user)
		{
			_transaction.UserId = user.Id;
			_transaction.User = user;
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
			_transaction.TransactionDate = transactionDate;
			return this;
		}

		public TransactionBuilder WithSavingGoalId(Guid? savingGoalId)
		{
			_transaction.SavingGoalId = savingGoalId;
			return this;
		}

		public TransactionBuilder WithSavingGoal(SavingGoal savingGoal)
		{
			_transaction.SavingGoalId = savingGoal.Id;
			_transaction.SavingGoal = savingGoal;
			return this;
		}

		public TransactionBuilder WithEventId(Guid? eventId)
		{
			_transaction.EventId = eventId;
			return this;
		}

		public TransactionBuilder WithEvent(Event eventEntity)
		{
			_transaction.EventId = eventEntity.Id;
			_transaction.Event = eventEntity;
			return this;
		}

		public TransactionBuilder WithDebtId(Guid? debtId)
		{
			_transaction.DebtId = debtId;
			return this;
		}

		public TransactionBuilder WithDebt(Debt debt)
		{
			_transaction.DebtId = debt.Id;
			_transaction.Debt = debt;
			return this;
		}

		public TransactionBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_transaction.CreatedTime = createdTime;
			_transaction.LastUpdatedTime = createdTime;
			return this;
		}

		public Transaction Build() => _transaction;
	}
}

