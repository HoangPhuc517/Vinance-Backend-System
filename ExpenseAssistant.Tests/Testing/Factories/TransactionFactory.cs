
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class TransactionFactory
	{
		public static Transaction CreateDefault(User user, Guid categoryId, decimal? amount = null)
		{
			return new TransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.Build();
		}

		public static Transaction CreateWithSavingGoal(User user, Guid categoryId, SavingGoal savingGoal, decimal? amount = null)
		{
			return new TransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithSavingGoal(savingGoal)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.Build();
		}

		public static Transaction CreateWithEvent(User user, Guid categoryId, Event eventEntity, decimal? amount = null)
		{
			return new TransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithEvent(eventEntity)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.Build();
		}

		public static Transaction CreateWithDebt(User user, Guid categoryId, Debt debt, decimal? amount = null)
		{
			return new TransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithDebt(debt)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.Build();
		}

		public static List<Transaction> CreateMany(User user, Guid categoryId, int count, decimal? amount = null)
		{
			var transactions = new List<Transaction>();
			var baseDate = DateTimeOffset.UtcNow;
			for (int i = 0; i < count; i++)
			{
				transactions.Add(new TransactionBuilder()
					.WithUser(user)
					.WithCategoryId(categoryId)
					.WithAmount(amount ?? 100000)
					.WithTransactionDate(baseDate.AddDays(-i))
					.Build());
			}
			return transactions;
		}
	}
}

