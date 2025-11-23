namespace ExpenseAssistant.Tests.Application.Blogs
{
    public class DeleteBlogCommandHandlerTests : BaseTest
    {
        private static DeleteBlogCommandHandler CreateHandler(
        DatabaseContext context,
        Guid? userId)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<DeleteBlogCommandHandler>>();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Blog>()).Returns(new GenericRepository<Blog>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            return new DeleteBlogCommandHandler(
                logger.Object,
                userService.Object,
                uowMock.Object
            );
        }
        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var handler = CreateHandler(context, null);
            var command = new DeleteBlogCommand(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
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

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);
            var command = new DeleteBlogCommand(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldDeleteBlogSuccessfully()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            var blog = BlogFactory.CreateDefault();
            await context.Blogs.AddAsync(blog);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);
            var command = new DeleteBlogCommand(blog.Id);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result);
            Assert.True(blog.IsDeleted);
        }

    }
}
