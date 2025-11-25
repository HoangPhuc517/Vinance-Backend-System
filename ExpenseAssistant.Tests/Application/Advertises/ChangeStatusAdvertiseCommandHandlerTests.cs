namespace ExpenseAssistant.Tests.Application.Advertises
{
    public class ChangeStatusAdvertiseCommandHandlerTests : BaseTest
    {
        private static ChangeStatusAdvertiseCommandHandler CreateHandler(DatabaseContext context, Guid? userId)
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Advertise>()).Returns(new GenericRepository<Advertise>(context));
            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var userContextMock = MockingHelper.CreateMock<IUserContextService>();
            userContextMock.Setup(u => u.GetUserId()).Returns(userId);

            return new ChangeStatusAdvertiseCommandHandler(
                Mock.Of<ILogger<ChangeStatusAdvertiseCommandHandler>>(),
                userContextMock.Object,
                uowMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldSetStatusToActive_WhenIsActiveTrue()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var ad = AdvertiseFactory.CreateDefault(AdvertiseStatus.Stopped.ToString());
            await context.Advertises.AddAsync(ad);
            await context.SaveChangesAsync();

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);

            var command = new ChangeStatusAdvertiseCommand
            (
                new ChangeStatusAdvertiseRequest
                {
                    Id = ad.Id,
                    IsActive = true
                }
            );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result);
            var updatedAd = await context.Advertises.FindAsync(ad.Id);
            Assert.Equal(AdvertiseStatus.Active.ToString(), updatedAd.Status);
        }

        [Fact]
        public async Task Handle_ShouldSetStatusToStopped_WhenIsActiveFalse()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var ad = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            await context.Advertises.AddAsync(ad);
            await context.SaveChangesAsync();

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);

            var command = new ChangeStatusAdvertiseCommand
            (
                new ChangeStatusAdvertiseRequest
                {
                    Id = ad.Id,
                    IsActive = false
                }
            );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result);
            var updatedAd = await context.Advertises.FindAsync(ad.Id);
            Assert.Equal(AdvertiseStatus.Stopped.ToString(), updatedAd.Status);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdIsNull()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, null);

            var command = new ChangeStatusAdvertiseCommand
            (
                new ChangeStatusAdvertiseRequest { Id = Guid.NewGuid(), IsActive = true }
            );

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenAdvertiseNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();
            var handler = CreateHandler(context, userId);

            var command = new ChangeStatusAdvertiseCommand
            (
                new ChangeStatusAdvertiseRequest { Id = Guid.NewGuid(), IsActive = true }
            );

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }
    }
}