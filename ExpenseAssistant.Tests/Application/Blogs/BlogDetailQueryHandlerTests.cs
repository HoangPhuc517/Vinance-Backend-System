

namespace ExpenseAssistant.Tests.Application.Blogs
{
    public class BlogDetailQueryHandlerTests : BaseTest
    {
        private static BlogDetailQueryHandler CreateHandler(
            DatabaseContext context
        )
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Blog>())
                .Returns(new GenericRepository<Blog>(context));
            uowMock.Setup(u => u.GetRepository<DefaultCategory>())
                .Returns(new GenericRepository<DefaultCategory>(context));

            var mapperMock = MockingHelper.CreateMock<IMapper>();

            mapperMock.Setup(m => m.Map<GetBlogDetailResponse>(It.IsAny<Blog>()))
                .Returns((Blog src) =>
                {
                    return new GetBlogDetailResponse
                    {
                        Id = src.Id,
                        Title = src.Title,
                        ContentHtml = src.ContentHtml,
                        ThumbnailUrl = src.ThumbnailUrl,
                        Category = new CategoryInfo()
                    };
                });

            return new BlogDetailQueryHandler(uowMock.Object, mapperMock.Object);
        }


        [Fact]
        public async Task Handle_ShouldThrow404_WhenBlogNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context);

            var query = new BlogDetailQuery(Guid.NewGuid());

            // Act
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(query, CancellationToken.None));

            // Assert
            Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }


        [Fact]
        public async Task Handle_ShouldReturnBlogDetail_WithCategoryInfo()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var category = DefaultCategoryFactory.CreateExpense("Ăn uống");

            await context.DefaultCategories.AddAsync(category);

            var blog = BlogFactory.CreateDefault(category.Id);
            await context.Blogs.AddAsync(blog);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new BlogDetailQuery(blog.Id);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(blog.Id, result.Id);
            Assert.Equal("Ăn uống", result.Category.Name);
            Assert.Equal(category.Id, result.Category.Id);
        }

        [Fact]
        public async Task Handle_ShouldReturnBlogDetail_WhenCategoryNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var blog = BlogFactory.CreateDefault(Guid.NewGuid());

            await context.Blogs.AddAsync(blog);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new BlogDetailQuery(blog.Id);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);

            // Category giữ nguyên (vì mapper default là empty CategoryResponse)
            Assert.Null(result.Category.Name);
            Assert.Null(result.Category.Icon);
            Assert.Equal(Guid.Empty, result.Category.Id); // vì chưa set
        }
    }
}
