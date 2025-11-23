namespace ExpenseAssistant.Tests.Testing.Factories
{
    public static class BlogFactory
    {
        public static Blog CreateDefault(Guid? categoryId = null, bool isPublished = false)
        {
            return new BlogBuilder()
                .WithCategoryId(categoryId ?? Guid.NewGuid())
                .WithIsPublished(isPublished)
                .Build();
        }

        public static Blog CreateWithTitle(string title, Guid? categoryId = null, bool isPublished = false)
        {
            return new BlogBuilder()
                .WithTitle(title)
                .WithCategoryId(categoryId ?? Guid.NewGuid())
                .WithIsPublished(isPublished)
                .Build();
        }
    }
}
