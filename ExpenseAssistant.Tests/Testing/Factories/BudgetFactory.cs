
namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class BudgetFactory
	{
		public static Budget CreateDefault(User user, Guid categoryId, decimal? amount = null)
		{
			var now = DateTimeOffset.UtcNow;
			return new BudgetBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 1000000)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(1))
				.Build();
		}

		public static Budget CreateWithDateRange(User user, Guid categoryId, DateTimeOffset startDate, DateTimeOffset endDate, decimal? amount = null)
		{
			return new BudgetBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount ?? 1000000)
				.WithStartDate(startDate)
				.WithEndDate(endDate)
				.Build();
		}

		public static Budget CreateWithAmountUsed(User user, Guid categoryId, decimal amount, decimal amountUsed)
		{
			var now = DateTimeOffset.UtcNow;
			return new BudgetBuilder()
				.WithUser(user)
				.WithCategoryId(categoryId)
				.WithAmount(amount)
				.WithAmountUsed(amountUsed)
				.WithStartDate(now)
				.WithEndDate(now.AddMonths(1))
				.Build();
		}

		public static List<Budget> CreateMany(User user, Guid categoryId, int count, decimal? amount = null)
		{
			var budgets = new List<Budget>();
			var now = DateTimeOffset.UtcNow;
			for (int i = 0; i < count; i++)
			{
				budgets.Add(new BudgetBuilder()
					.WithUser(user)
					.WithCategoryId(categoryId)
					.WithAmount(amount ?? 1000000)
					.WithStartDate(now.AddMonths(i))
					.WithEndDate(now.AddMonths(i + 1))
					.Build());
			}
			return budgets;
		}
	}
}

