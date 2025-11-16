
namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class PersonalCategoryBuilder
	{
		private readonly PersonalCategory _category;

		public PersonalCategoryBuilder()
		{
			_category = new PersonalCategory
			{
				Id = Guid.NewGuid(),
				Name = "Test Personal Category",
				Type = "Expense",
				Icon = "icon-test",
				ParentId = null,
				DefaultParentId = null,
				CreatedTime = DateTimeOffset.UtcNow,
				LastUpdatedTime = DateTimeOffset.UtcNow
			};
		}

		public PersonalCategoryBuilder WithId(Guid id)
		{
			_category.Id = id;
			return this;
		}

		public PersonalCategoryBuilder WithUserId(Guid userId)
		{
			_category.UserId = userId;
			return this;
		}

		public PersonalCategoryBuilder WithUser(User user)
		{
			_category.UserId = user.Id;
			_category.User = user;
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

		public PersonalCategoryBuilder WithParent(PersonalCategory parent)
		{
			_category.ParentId = parent.Id;
			_category.Parent = parent;
			return this;
		}

		public PersonalCategoryBuilder WithDefaultParentId(Guid? defaultParentId)
		{
			_category.DefaultParentId = defaultParentId;
			return this;
		}

		public PersonalCategoryBuilder WithDefaultParent(DefaultCategory defaultParent)
		{
			_category.DefaultParentId = defaultParent.Id;
			_category.DefaultParent = defaultParent;
			return this;
		}

		public PersonalCategoryBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_category.CreatedTime = createdTime;
			_category.LastUpdatedTime = createdTime;
			return this;
		}

		public PersonalCategory Build() => _category;
	}
}

