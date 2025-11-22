
namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class PersonalCategoryBuilder
	{
		private readonly PersonalCategory _category;

		public PersonalCategoryBuilder()
		{
			_category = new PersonalCategory
			{
				Name = "Test Personal Category",
				Type = "Expense",
				Icon = $"icon-test-{Guid.NewGuid}"
			};
		}

		public PersonalCategoryBuilder WithUserId(Guid userId)
		{
			_category.UserId = userId;
			return this;
		}

		public PersonalCategoryBuilder WithName(string name)
		{
			_category.Name = name;
			return this;
		}

		public PersonalCategoryBuilder WithType(string type)
		{
			_category.Type = type;
			return this;
		}

		public PersonalCategoryBuilder WithIcon(string icon)
		{
			_category.Icon = icon;
			return this;
		}

		public PersonalCategoryBuilder WithParentId(Guid? parentId)
		{
			_category.ParentId = parentId;
			return this;
		}

		public PersonalCategoryBuilder WithDefaultParentId(Guid? defaultParentId)
		{
			_category.DefaultParentId = defaultParentId;
			return this;
		}

		public PersonalCategory Build() => _category;
	}
}

