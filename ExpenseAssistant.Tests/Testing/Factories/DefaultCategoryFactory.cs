namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class DefaultCategoryFactory
	{
		public static DefaultCategory CreateDefault(string? name = null, string? type = null)
		{
			return new DefaultCategoryBuilder()
				.WithName(name ?? "Test Category")
				.WithType(type ?? "Expense")
				.Build();
		}

		public static DefaultCategory CreateExpense(string name)
		{
			return new DefaultCategoryBuilder()
				.WithName(name)
				.WithType("Expense")
				.Build();
		}

		public static DefaultCategory CreateIncome(string name)
		{
			return new DefaultCategoryBuilder()
				.WithName(name)
				.WithType("Income")
				.Build();
		}

		public static DefaultCategory CreateWithParent(DefaultCategory parent, string name, string? type = null)
		{
			return new DefaultCategoryBuilder()
				.WithParent(parent)
				.WithName(name)
				.WithType(type ?? "Expense")
				.Build();
		}

		public static List<DefaultCategory> CreateMany(int count, string? type = null)
		{
			var categories = new List<DefaultCategory>();
			for (int i = 0; i < count; i++)
			{
				var typyI = string.Empty;
                    if (i % 2 == 0)
                    {
						typyI = FlowCate.Income.ToString();
                    }
                    else typyI = FlowCate.Expense.ToString();

				categories.Add(new DefaultCategoryBuilder()
					.WithName($"Category {i}")
					.WithType(type ?? typyI)
					.WithIcon($"icon-{i}")
					.Build());
			}
			return categories;
		}

		public static List<DefaultCategory> CreateExpenseCategories()
		{
			return new List<DefaultCategory>
			{
				CreateExpense("Food"),
				CreateExpense("Transport"),
				CreateExpense("Shopping"),
				CreateExpense("Bills"),
				CreateExpense("Entertainment")
			};
		}

		public static List<DefaultCategory> CreateIncomeCategories()
		{
			return new List<DefaultCategory>
			{
				CreateIncome("Salary"),
				CreateIncome("Bonus"),
				CreateIncome("Investment"),
				CreateIncome("Other")
			};
		}
	}
}

