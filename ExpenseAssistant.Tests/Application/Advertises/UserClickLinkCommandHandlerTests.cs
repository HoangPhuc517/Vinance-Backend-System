namespace ExpenseAssistant.Tests.Application.Advertises
{
    public class UserClickLinkCommandHandlerTests : BaseTest
    {
        private static UserClickLinkCommandHandler CreateHandler(DatabaseContext context)
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Advertise>()).Returns(new GenericRepository<Advertise>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            var logger = MockingHelper.CreateMock<ILogger<UserClickLinkCommandHandler>>();

            return new UserClickLinkCommandHandler(
                logger.Object,
                uowMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldIncrementClickCountAndReturnRedirectUrl()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var ad = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            ad.ClickCount = 5;
            await context.Advertises.AddAsync(ad);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var command = new UserClickLinkCommand(ad.Id);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(ad.RedirectUrl, result);
            Assert.Equal(6, ad.ClickCount);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenAdvertiseNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context);
            var command = new UserClickLinkCommand(Guid.NewGuid());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }

    }
}
