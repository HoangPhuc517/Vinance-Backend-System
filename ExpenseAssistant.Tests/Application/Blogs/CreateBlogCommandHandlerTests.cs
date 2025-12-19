namespace ExpenseAssistant.Tests.Application.Blogs
{
    public class CreateBlogCommandHandlerTests : BaseTest
    {
        private static CreateBlogCommandHandler CreateHandler(
            DatabaseContext context,
            Guid? userId = null
        )
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Blog>()).Returns(new GenericRepository<Blog>(context));
            uowMock.Setup(u => u.GetRepository<DefaultCategory>()).Returns(new GenericRepository<DefaultCategory>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.RollBack()).Verifiable();

            uowMock.Setup(u => u.SaveAsync())
                .Returns(async () =>
                {
                    await context.SaveChangesAsync();
                });


            var userContextMock = MockingHelper.CreateMock<IUserContextService>();
            userContextMock.Setup(u => u.GetUserId()).Returns(userId);

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<Blog>(It.IsAny<BlogRequest>()))
                .Returns((BlogRequest src) => new Blog
                {
                    Title = src.Title,
                    ContentHtml = src.ContentHtml,
                    ContentJson = !string.IsNullOrEmpty(src.ContentJson) ? JsonNode.Parse(src.ContentJson) as JsonObject : null,
                    ThumbnailUrl = src.ThumbnailUrl == null ? null : "https://cloudinary.com/fake-thumbnail.jpg",
                    IsPublished = src.IsPublished,
                    CategoryId = src.CategoryId
                });

            var cloudinaryMock = MockingHelper.CreateMock<ICloudinaryService>();
            cloudinaryMock.Setup(c => c.UploadImageAsync(It.IsAny<IFormFile>(), null))
                .ReturnsAsync("https://cloudinary.com/fake-thumbnail.jpg");
            cloudinaryMock.Setup(c => c.ReplaceImageUrls(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new Dictionary<string, string>
                {
                    { "temp_url", "https://cloudinary.com/replaced.jpg" }
                });


            cloudinaryMock.Setup(c => c.DeleteTempImages())
                .Returns(Task.CompletedTask);

            var loggerMock = MockingHelper.CreateMock<ILogger<CreateBlogCommandHandler>>();

            return new CreateBlogCommandHandler(
                loggerMock.Object,
                userContextMock.Object,
                uowMock.Object,
                mapperMock.Object,
                cloudinaryMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserNotAuthenticated()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, null);

            var command = new CreateBlogCommand(new BlogRequest
            {
                Title = "Test Blog",
                ContentHtml = "<p>Content</p>",
                ContentJson = "{}"
            });

            // Act
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            // Assert
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldCreateBlog_Successfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image content"));
            var file = new FormFile(stream, 0, stream.Length, "thumbnail", "thumbnail.jpg");

            var jsonContent = "{\"ops\":[{\"insert\":\"Hello\"}]}";
            var command = new CreateBlogCommand(new BlogRequest
            {
                Title = "Test Blog",
                ContentHtml = "<p>Hello</p>",
                ContentJson = jsonContent,
                ThumbnailUrl = file,
                CategoryId = category.Id,
                IsPublished = true
            });

            // Act
            var blogId = await handler.Handle(command, CancellationToken.None);

            // Assert
            var blogInDb = await context.Blogs.FirstOrDefaultAsync(b => b.Id == blogId);
            Assert.NotNull(blogInDb);
            Assert.Equal(user.Id.ToString(), blogInDb.CreatedBy);
            Assert.Equal("<p>Hello</p>", blogInDb.ContentHtml);
            Assert.NotNull(blogInDb.ContentJson);
            Assert.Equal("https://cloudinary.com/fake-thumbnail.jpg", blogInDb.ThumbnailUrl);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenThumbnailIsNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var command = new CreateBlogCommand(new BlogRequest
            {
                Title = "Blog without thumbnail",
                ContentHtml = "<p>No thumbnail</p>",
                ContentJson = "{}",
                ThumbnailUrl = null,
                CategoryId = category.Id,
                IsPublished = false
            });

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            // Assert
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenContentJsonIsEmpty()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var command = new CreateBlogCommand(new BlogRequest
            {
                Title = "Empty JSON",
                ContentHtml = "<p>Test</p>",
                ContentJson = "",
                CategoryId = category.Id,
                IsPublished = true
            });
            
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            // Assert
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow500_WhenExceptionOccurs()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var repoMock = MockingHelper.CreateMock<IGenericRepository<Blog>>();
            repoMock.Setup(r => r.InsertAsync(It.IsAny<Blog>()))
                .ThrowsAsync(new Exception("DB error"));

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Blog>())
                .Returns(repoMock.Object);

            var userContextMock = MockingHelper.CreateMock<IUserContextService>();
            userContextMock.Setup(u => u.GetUserId()).Returns(Guid.NewGuid());

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<Blog>(It.IsAny<BlogRequest>()))
                .Returns(new Blog());

            var cloudinaryMock = MockingHelper.CreateMock<ICloudinaryService>();
            cloudinaryMock.Setup(c => c.ReplaceImageUrls(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new Dictionary<string, string>());
            cloudinaryMock.Setup(c => c.DeleteTempImages())
                .Returns(Task.CompletedTask);

            var handler = new CreateBlogCommandHandler(
                MockingHelper.CreateMock<ILogger<CreateBlogCommandHandler>>().Object,
                userContextMock.Object,
                uowMock.Object,
                mapperMock.Object,
                cloudinaryMock.Object
            );

            var command = new CreateBlogCommand(new BlogRequest
            {
                Title = "Error case",
                ContentHtml = "<p>Error</p>",
                ContentJson = "{}"
            });

            // Act
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError, ex.ErrorCode);
        }
    }
}
