
namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class BlogBuilder : BaseEntityBuilder<Blog>
	{
		public BlogBuilder()
		{
			Entity = new Blog
			{
				Title = "Test Blog",
				ContentJson = new JsonObject(),
				ContentHtml = "<p>Test Content</p>",
				IsPublished = false,
				ThumbnailUrl = "https://example.com/thumbnail.jpg",
				CategoryId = Guid.NewGuid()
			};
		}

		public BlogBuilder WithCategoryId(Guid categoryId)
		{
			Entity.CategoryId = categoryId;
			return this;
		}

		public BlogBuilder WithCategory(DefaultCategory category)
		{
			Entity.CategoryId = category.Id;
			Entity.Category = category;
			return this;
		}

		public BlogBuilder WithTitle(string title)
		{
			Entity.Title = title;
			return this;
		}

		public BlogBuilder WithContentJson(JsonObject contentJson)
		{
			Entity.ContentJson = contentJson;
			return this;
		}

		public BlogBuilder WithContentHtml(string contentHtml)
		{
			Entity.ContentHtml = contentHtml;
			return this;
		}

		public BlogBuilder WithIsPublished(bool isPublished)
		{
			Entity.IsPublished = isPublished;
			return this;
		}

		public BlogBuilder WithThumbnailUrl(string thumbnailUrl)
		{
			Entity.ThumbnailUrl = thumbnailUrl;
			return this;
		}

		public override Blog Build() => Entity;
	}
}

