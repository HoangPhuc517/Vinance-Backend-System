
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class TransactionFactory
	{
		public static Transaction CreateDefault(Guid userId, Guid categoryId, decimal? amount = null, DateTimeOffset? date = null)
		{
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(date ?? now)
				.Build();
		}

		public static Transaction CreateWithSavingId(Guid userId, Guid categoryId, Guid savingGoalId, decimal? amount = null, DateTimeOffset? date = null)
		{
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithSavingGoalId(savingGoalId)
				.WithAmount(amount ?? 100000)
                .WithTransactionDate(date ?? now)
                .Build();
		}

		public static Transaction CreateWithEvent(Guid userId, Guid categoryId, Guid eventId, decimal? amount = null, DateTimeOffset? date = null)
		{
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithEventId(eventId)
				.WithAmount(amount ?? 100000)
                .WithTransactionDate(date ?? now)
                .Build();
		}

		public static Transaction CreateWithDebt(Guid userId, Guid categoryId, Guid debtId, decimal? amount = null, DateTimeOffset? date = null)
		{
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            return new TransactionBuilder()
				.WithUserId(userId)
				.WithCategoryId(categoryId)
				.WithDebtId(debtId)
				.WithAmount(amount ?? 100000)
                .WithTransactionDate(date ?? now)
                .Build();
		}

		public static List<Transaction> CreateMany(Guid userId, Guid categoryId, int count, decimal? amount = null, Guid? savingId = null, Guid? eventId = null, Guid? debtId = null)
		{
			var transactions = new List<Transaction>();
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            var baseDate = now;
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

