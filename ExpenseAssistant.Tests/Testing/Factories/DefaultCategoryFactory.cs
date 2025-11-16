namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class DefaultCategoryFactory
	{
		public static DefaultCategory CreateDefault(string? name = null, string? type = null)
		{
			return new DefaultCategoryBuilder()
				.WithName(name ?? "Test Category")
				.WithType(type ?? "Expense")
				.WithIcon("icon-test")
				.Build();
		}

		public static DefaultCategory CreateExpense(string name, string? icon = null)
		{
			return new DefaultCategoryBuilder()
				.WithName(name)
				.WithType("Expense")
				.WithIcon(icon ?? "icon-expense")
				.Build();
		}

		public static DefaultCategory CreateIncome(string name, string? icon = null)
		{
			return new DefaultCategoryBuilder()
				.WithName(name)
				.WithType("Income")
				.WithIcon(icon ?? "icon-income")
				.Build();
		}

		public static DefaultCategory CreateWithParent(DefaultCategory parent, string name, string? type = null)
		{
			return new DefaultCategoryBuilder()
				.WithParent(parent)
				.WithName(name)
				.WithType(type ?? "Expense")
				.WithIcon("icon-test")
				.Build();
		}

		public static List<DefaultCategory> CreateMany(int count, string? type = null)
		{
			var categories = new List<DefaultCategory>();
			for (int i = 0; i < count; i++)
			{
				categories.Add(new DefaultCategoryBuilder()
					.WithName($"Category {i}")
					.WithType(type ?? "Expense")
					.WithIcon($"icon-{i}")
					.Build());
			}
			return categories;
		}

		public static List<DefaultCategory> CreateExpenseCategories()
		{
			return new List<DefaultCategory>
			{
				CreateExpense("Food", "icon-food"),
				CreateExpense("Transport", "icon-transport"),
				CreateExpense("Shopping", "icon-shopping"),
				CreateExpense("Bills", "icon-bills"),
				CreateExpense("Entertainment", "icon-entertainment")
			};
		}

		public static List<DefaultCategory> CreateIncomeCategories()
		{
			return new List<DefaultCategory>
			{
				CreateIncome("Salary", "icon-salary"),
				CreateIncome("Bonus", "icon-bonus"),
				CreateIncome("Investment", "icon-investment"),
				CreateIncome("Other", "icon-other")
			};
		}
	}
}

