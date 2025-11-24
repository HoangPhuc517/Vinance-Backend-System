namespace ExpenseAssistant.Tests.Application.UserDevices
{
    public class UnRegisterDeviceTokenCommandHandlerTests : BaseTest
    {
        private static UnRegisterDeviceTokenCommandHandler CreateHandler(DatabaseContext context)
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<UserDevice>()).Returns(new GenericRepository<UserDevice>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            var logger = MockingHelper.CreateMock<ILogger<UnRegisterDeviceTokenCommandHandler>>();

            return new UnRegisterDeviceTokenCommandHandler(
                logger.Object,
                uowMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnTrue_WhenTokenExists()
        {
            // Arrange
            var tokenValue = "token123";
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

            var handler = CreateHandler(context);
            var command = new UnRegisterDeviceTokenCommand(tokenValue);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result);
            Assert.True(existingToken.IsActive);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenTokenNotFound()
        {
            // Arrange
            var tokenValue = "token123";
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context);
            var command = new UnRegisterDeviceTokenCommand(tokenValue);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }
    }
}
