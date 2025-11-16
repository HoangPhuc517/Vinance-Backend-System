namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class DefaultCategoryBuilder
	{
		private readonly DefaultCategory _category;

		public DefaultCategoryBuilder()
		{
			_category = new DefaultCategory
			{
				Id = Guid.NewGuid(),
				Name = "Test Category",
				Type = "Expense",
				Icon = "icon-test",
				ParentId = null,
				CreatedTime = DateTimeOffset.UtcNow,
				LastUpdatedTime = DateTimeOffset.UtcNow
			};
		}

		public DefaultCategoryBuilder WithId(Guid id)
		{
			_category.Id = id;
			return this;
		}

		public DefaultCategoryBuilder WithName(string name)
		{
			_category.Name = name;
			return this;
		}

		public DefaultCategoryBuilder WithType(string type)
		{
			_category.Type = type;
			return this;
		}

		public DefaultCategoryBuilder WithIcon(string icon)
		{
			_category.Icon = icon;
			return this;
		}

		public DefaultCategoryBuilder WithParentId(Guid? parentId)
		{
			_category.ParentId = parentId;
			return this;
		}

		public DefaultCategoryBuilder WithParent(DefaultCategory parent)
		{
			_category.ParentId = parent.Id;
			_category.Parent = parent;
			return this;
		}

		public DefaultCategoryBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_category.CreatedTime = createdTime;
			_category.LastUpdatedTime = createdTime;
			return this;
		}

		public DefaultCategory Build() => _category;
	}
}

