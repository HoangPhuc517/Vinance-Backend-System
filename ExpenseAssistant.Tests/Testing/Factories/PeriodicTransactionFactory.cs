namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class PeriodicTransactionFactory
	{
		public static PeriodicTransaction CreateDefault(User user, Guid categoryId, decimal? amount = null)
		{
			return new PeriodicTransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.WithTypeOfPeriod("Monthly")
				.WithNumberOfPeriods(1)
				.WithIsActive(true)
				.Build();
		}

		public static PeriodicTransaction CreateWeekly(User user, Guid categoryId, List<DayOfWeek> dayOfWeeks, decimal? amount = null)
		{
			return new PeriodicTransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.WithTypeOfPeriod("Weekly")
				.WithNumberOfPeriods(1)
				.WithDayOfWeeks(dayOfWeeks)
				.WithIsActive(true)
				.Build();
		}

		public static PeriodicTransaction CreateWithRepetitions(User user, Guid categoryId, int numberOfRepetitions, decimal? amount = null)
		{
			return new PeriodicTransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.WithTypeOfPeriod("Monthly")
				.WithNumberOfPeriods(1)
				.WithNumberOfRepetitions(numberOfRepetitions)
				.WithIsActive(true)
				.Build();
		}

		public static PeriodicTransaction CreateWithEndDate(User user, Guid categoryId, DateTimeOffset endDate, decimal? amount = null)
		{
			return new PeriodicTransactionBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 100000)
				.WithTransactionDate(DateTimeOffset.UtcNow)
				.WithTypeOfPeriod("Monthly")
				.WithNumberOfPeriods(1)
				.WithEndDate(endDate)
				.WithIsActive(true)
				.Build();
		}
	}
}

