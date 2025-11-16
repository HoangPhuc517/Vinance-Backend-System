namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class SavingGoalFactory
	{
		public static SavingGoal CreateDefault(User user, SavingType savingType, decimal? targetAmount = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount ?? 10000000)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(12))
				.Build();
		}

		public static SavingGoal CreateWithDateRange(User user, SavingType savingType, DateTimeOffset startDate, DateTimeOffset endDate, decimal? targetAmount = null)
		{
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount ?? 10000000)
				.WithStartDate(startDate)
				.WithEndDate(endDate)
				.Build();
		}

		public static SavingGoal CreateWithProgress(User user, SavingType savingType, decimal targetAmount, decimal amountAvailable)
		{
			var now = DateTimeOffset.UtcNow;
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount)
				.WithAmountAvailable(amountAvailable)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(12))
				.Build();
		}

		public static SavingGoal CreateCompleted(User user, SavingType savingType, decimal targetAmount)
		{
			var now = DateTimeOffset.UtcNow;
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount)
				.WithAmountAvailable(targetAmount)
				.WithStartDate(now.AddMonths(-12))
				.WithEndDate(now)
				.WithCompleteDate(now)
				.WithStatus("Completed")
				.Build();
		}

		public static SavingGoal CreateActive(User user, SavingType savingType, decimal? targetAmount = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount ?? 10000000)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(12))
				.WithStatus("Active")
				.Build();
		}

		public static SavingGoal CreatePaused(User user, SavingType savingType, decimal? targetAmount = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount ?? 10000000)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(12))
				.WithStatus("Paused")
				.Build();
		}

		public static SavingGoal CreateWithNote(User user, SavingType savingType, string note, decimal? targetAmount = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new SavingGoalBuilder()
				.WithUser(user)
				.WithSavingType(savingType)
				.WithTargetAmount(targetAmount ?? 10000000)
				.WithNote(note)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(12))
				.Build();
		}

		public static List<SavingGoal> CreateMany(User user, SavingType savingType, int count, decimal? targetAmount = null)
		{
			var goals = new List<SavingGoal>();
			var now = DateTimeOffset.UtcNow;
			for (int i = 0; i < count; i++)
			{
				goals.Add(new SavingGoalBuilder()
					.WithUser(user)
					.WithSavingType(savingType)
					.WithTargetAmount(targetAmount ?? 10000000)
					.WithStartDate(now.AddMonths(i))
					.WithEndDate(now.AddMonths(i + 12))
					.Build());
			}
			return goals;
		}
	}
}

