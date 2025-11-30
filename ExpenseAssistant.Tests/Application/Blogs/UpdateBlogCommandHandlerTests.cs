namespace ExpenseAssistant.Tests.Application.Blogs
{
    public class UpdateBlogCommandHandlerTests : BaseTest
    {
        private static UpdateBlogCommandHandler CreateHandler(
            DatabaseContext context,
            Guid? userId = null
        )
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<Blog>())
                .Returns(new GenericRepository<Blog>(context));

            uowMock.Setup(u => u.SaveAsync())
                .Returns(async () =>
                {
                    await context.SaveChangesAsync();
                });

            var userContextMock = MockingHelper.CreateMock<IUserContextService>();
            userContextMock.Setup(u => u.GetUserId()).Returns(userId);

            var cloudinaryMock = MockingHelper.CreateMock<ICloudinaryService>();

            cloudinaryMock.Setup(c => c.UploadImageAsync(It.IsAny<IFormFile>(), null))
                .ReturnsAsync("https://cloudinary.com/new-thumbnail.jpg");

            cloudinaryMock.Setup(c => c.ReplaceImageUrls(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new Dictionary<string, string>
                {
                    { "old-url", "new-url" }
                });

            cloudinaryMock.Setup(c => c.DeleteTempImages())
                .Returns(Task.CompletedTask);

            var loggerMock = MockingHelper.CreateMock<ILogger<UpdateBlogCommandHandler>>();

            return new UpdateBlogCommandHandler(
                loggerMock.Object,
                userContextMock.Object,
                uowMock.Object,
                cloudinaryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserNotAuthenticated()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, null);

            var command = new UpdateBlogCommand(new BlogRequest
            {
                Title = "Updated",
                ContentHtml = "<p>Updated</p>",
                ContentJson = "{}"
            }, Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow404_WhenBlogNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, Guid.NewGuid());

            var command = new UpdateBlogCommand( new BlogRequest
            {
                Title = "Updated",
                ContentHtml = "<p>Updated</p>",
                ContentJson = "{}"
            }, Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldUpdateBlogSuccessfully_WithThumbnail()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blog = new Blog
            {
                Id = Guid.NewGuid(),
                Title = "Old Title",
                ContentHtml = "old-html",
                ContentJson = JsonNode.Parse("{\"old\":true}") as JsonObject,
                CategoryId = category.Id,
                ThumbnailUrl = "old-thumbnail",
                IsPublished = false,
                CreatedBy = user.Id.ToString()
            };

            await context.Blogs.AddAsync(blog);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");

            var command = new UpdateBlogCommand(new BlogRequest
            {
                Title = "New Title",
                ContentHtml = "old-url",
                ContentJson = "{\"ops\":[]}",
                ThumbnailUrl = file,
                CategoryId = category.Id,
                IsPublished = true
            }, blog.Id);

            var result = await handler.Handle(command, CancellationToken.None);

            var blogInDb = await context.Blogs.FindAsync(blog.Id);

            Assert.True(result);
            Assert.NotNull(blogInDb);
            Assert.Equal("New Title", blogInDb.Title);
            Assert.Equal("new-url", blogInDb.ContentHtml);
            Assert.NotNull(blogInDb.ContentJson);
            Assert.Equal("https://cloudinary.com/new-thumbnail.jpg", blogInDb.ThumbnailUrl);
            Assert.True(blogInDb.IsPublished);
            Assert.Equal(user.Id.ToString(), blogInDb.LastUpdatedBy);
        }

        [Fact]
        public async Task Handle_ShouldUpdateBlogSuccessfully_WithoutThumbnail()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blog = new Blog
            {
                Id = Guid.NewGuid(),
                Title = "Old Title",
                ContentHtml = "old-html",
                ContentJson = JsonNode.Parse("{\"old\":true}") as JsonObject,
                ThumbnailUrl = "https://cloudinary.com/new-thumbnail.jpg",
                CategoryId = category.Id,
                IsPublished = false,
                CreatedBy = user.Id.ToString()
            };

            await context.Blogs.AddAsync(blog);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var command = new UpdateBlogCommand(new BlogRequest
            {
                Title = "Updated",
                ContentHtml = "old-url",
                ContentJson = "{\"ops\":[]}",
                ThumbnailUrl = null,
                CategoryId = category.Id,
                IsPublished = true
            }, blog.Id);

            var result = await handler.Handle(command, CancellationToken.None);

            var blogInDb = await context.Blogs.FindAsync(blog.Id);

            Assert.True(result);
            Assert.Equal("Updated", blogInDb!.Title);
            Assert.Equal("new-url", blogInDb.ContentHtml);
        }
    }
}
