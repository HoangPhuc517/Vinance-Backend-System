namespace ExpenseAssistant.Tests.Testing.Factories
{
    public static class PersonalCategoryFactory
    {
        public static PersonalCategory CreateExpense(Guid userId, string name, Guid? defaultParentId = null, Guid? parentId = null)
        {
            return new PersonalCategoryBuilder()
                .WithUserId(userId)
                .WithName(name)
                .WithType("Expense")
                .WithIcon("icon-expense")
                .WithDefaultParentId(defaultParentId)
                .WithParentId(parentId)
                .Build();
        }

        public static PersonalCategory CreateIncome(Guid userId, string name, Guid? defaultParentId = null, Guid? parentId = null)
        {
            return new PersonalCategoryBuilder()
                .WithUserId(userId)
                .WithName(name)
                .WithType("Income")
                .WithIcon("icon-income")
                .WithDefaultParentId(defaultParentId)
                .WithParentId(parentId)
                .Build();
        }

        public static List<PersonalCategory> CreateMany(Guid userId, int count, Guid? defaultParentId = null, Guid? parentId = null)
        {
            var list = new List<PersonalCategory>();
            string type = string.Empty;

            for (int i = 0; i < count; i++)
            {
                if (i % 2 == 0)
                {
                    type = FlowCate.Income.ToString();
                }
                else type = FlowCate.Expense.ToString();

                list.Add(new PersonalCategoryBuilder()
                    .WithUserId(userId)
                    .WithName($"Personal Category {i}")
                    .WithType(type)
                    .WithIcon($"icon-{i}")
                    .WithDefaultParentId(defaultParentId)
                    .WithParentId(parentId)
                    .Build());
            }

            return list;
        }
    }
}
