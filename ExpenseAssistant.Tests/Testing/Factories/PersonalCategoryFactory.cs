namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class PersonalCategoryFactory
	{
		public static PersonalCategory CreateDefault(User user, Guid? defaultParentId = null)
		{
			return new PersonalCategoryBuilder()
				.WithUser(user)
				.WithName("Test Personal Category")
				.WithType("Expense")
				.WithIcon("icon-test")
				.WithDefaultParentId(defaultParentId)
				.Build();
		}

		public static PersonalCategory CreateExpense(User user, string name, Guid? defaultParentId = null)
		{
			return new PersonalCategoryBuilder()
				.WithUser(user)
				.WithName(name)
				.WithType("Expense")
				.WithIcon("icon-expense")
				.WithDefaultParentId(defaultParentId)
				.Build();
		}

		public static PersonalCategory CreateIncome(User user, string name, Guid? defaultParentId = null)
		{
			return new PersonalCategoryBuilder()
				.WithUser(user)
				.WithName(name)
				.WithType("Income")
				.WithIcon("icon-income")
				.WithDefaultParentId(defaultParentId)
				.Build();
		}

		public static PersonalCategory CreateWithParent(User user, PersonalCategory parent, string name)
		{
			return new PersonalCategoryBuilder()
				.WithUser(user)
				.WithParent(parent)
				.WithName(name)
				.WithType("Expense")
				.WithIcon("icon-test")
				.Build();
		}

		public static PersonalCategory CreateWithDefaultParent(User user, DefaultCategory defaultParent, string name)
		{
			return new PersonalCategoryBuilder()
				.WithUser(user)
				.WithDefaultParent(defaultParent)
				.WithName(name)
				.WithType("Expense")
				.WithIcon("icon-test")
				.Build();
		}

		public static List<PersonalCategory> CreateMany(User user, int count, Guid? defaultParentId = null)
		{
			var categories = new List<PersonalCategory>();
			for (int i = 0; i < count; i++)
			{
				categories.Add(new PersonalCategoryBuilder()
					.WithUser(user)
					.WithName($"Personal Category {i}")
					.WithType("Expense")
					.WithIcon($"icon-{i}")
					.WithDefaultParentId(defaultParentId)
					.Build());
			}
			return categories;
		}
	}
}

