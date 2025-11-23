namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class BlogStatisticQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnCorrectCounts()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(isPublished: true),
                BlogFactory.CreateDefault(isPublished: false),
                BlogFactory.CreateDefault(isPublished: true),
                BlogFactory.CreateDefault(isPublished: false),
            };

            blogs[3].DeletedTime = DateTimeOffset.UtcNow;

            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = new BlogStatisticQueryHandler(
                MockingHelper.CreateMock<ILogger<BlogStatisticQueryHandler>>().Object,
                new UnitOfWork(context)
            );

            var result = await handler.Handle(new BlogStatisticQuery(), default);

            Assert.Equal(3, result.TotalBlogs);
            Assert.Equal(2, result.PublishedBlogs);
            Assert.Equal(1, result.PrivateBlogs);
        }

    }
}
