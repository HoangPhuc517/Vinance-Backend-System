namespace ExpenseAssistant.Tests.Application.UserDevices
{
    public class RegisterDeviceTokenCommandHandlerTests
    {
        private static RegisterDeviceTokenCommandHandler CreateHandler(DatabaseContext context, Guid? userId)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<UserDevice>()).Returns(new GenericRepository<UserDevice>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            var logger = MockingHelper.CreateMock<ILogger<RegisterDeviceTokenCommandHandler>>();

            return new RegisterDeviceTokenCommandHandler(
                logger.Object,
                uowMock.Object,
                userService.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldInsertNewToken_WhenTokenDoesNotExist()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);
            var command = new RegisterDeviceTokenCommand(new RegisterDeviceTokenRequest
            {
                DeviceToken = "token123",
                DeviceType = "Android"
            });

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotEqual(Guid.Empty, result);
        }

        [Fact]
        public async Task Handle_ShouldUpdateExistingToken_WhenTokenExists()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var existingToken = new UserDevice
            {
                Id = Guid.NewGuid(),
                DeviceToken = "token123",
                IsActive = false,
                User = user
            };
            await context.UserDevices.AddAsync(existingToken);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);
            var command = new RegisterDeviceTokenCommand(new RegisterDeviceTokenRequest
            {
                DeviceToken = "token123"
            });

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(existingToken.Id, result);
            Assert.True(existingToken.IsActive);
        }
    }
}
