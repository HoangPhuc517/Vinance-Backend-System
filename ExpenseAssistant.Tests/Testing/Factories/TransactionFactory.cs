
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class TransactionFactory
	{
		public static Transaction CreateDefault(Guid userId, Guid categoryId, decimal? amount = null, DateTimeOffset? date = null)
		{
			return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(date ?? DateTimeOffset.UtcNow)
				.Build();
		}

		public static Transaction CreateWithSavingId(Guid userId, Guid categoryId, Guid savingGoalId, decimal? amount = null, DateTimeOffset? date = null)
		{
			return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithSavingGoalId(savingGoalId)
				.WithAmount(amount ?? 100000)
                .WithTransactionDate(date ?? DateTimeOffset.UtcNow)
                .Build();
		}

		public static Transaction CreateWithEvent(Guid userId, Guid categoryId, Guid eventId, decimal? amount = null, DateTimeOffset? date = null)
		{
			return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithEventId(eventId)
				.WithAmount(amount ?? 100000)
                .WithTransactionDate(date ?? DateTimeOffset.UtcNow)
                .Build();
		}

		public static Transaction CreateWithDebt(Guid userId, Guid categoryId, Guid debtId, decimal? amount = null, DateTimeOffset? date = null)
		{
			return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithDebtId(debtId)
				.WithAmount(amount ?? 100000)
                .WithTransactionDate(date ?? DateTimeOffset.UtcNow)
                .Build();
		}

		public static List<Transaction> CreateMany(Guid userId, Guid categoryId, int count, decimal? amount = null, Guid? savingId = null, Guid? eventId = null, Guid? debtId = null)
		{
			var transactions = new List<Transaction>();
			var baseDate = DateTimeOffset.UtcNow.ToUniversalTime();
			for (int i = 0; i < count; i++)
			{
				transactions.Add(new TransactionBuilder()
					.WithUserId(userId)
					.WithCategoryId(categoryId)
					.WithAmount(amount ?? 100000)
					.WithTransactionDate(baseDate.AddDays(-i))
					.WithSavingGoalId(savingId)
					.WithEventId(eventId)
					.WithDebtId(debtId)
					.Build());
			}
			return transactions;
		}
	}
}

