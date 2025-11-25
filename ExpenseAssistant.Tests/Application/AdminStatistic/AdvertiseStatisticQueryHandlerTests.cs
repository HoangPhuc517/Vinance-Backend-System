namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class AdvertiseStatisticQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnAdvertiseStatisticsSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            // Seed dữ liệu
            var advertises = new List<Advertise>
            {
               AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString()),
               AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString()),
               AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString()),
               AdvertiseFactory.CreateDefault(AdvertiseStatus.Completed.ToString()),
               AdvertiseFactory.CreateDefault(AdvertiseStatus.Completed.ToString()),
            };

            advertises[4].DeletedTime = DateTimeOffset.UtcNow;

            await context.Advertises.AddRangeAsync(advertises);
            await context.SaveChangesAsync();

            var loggerMock = MockingHelper.CreateMock<ILogger<AdvertiseStatisticQueryHandler>>();

            var uow = new UnitOfWork(context);

            var handler = new AdvertiseStatisticQueryHandler(loggerMock.Object, uow);

            var query = new AdvertiseStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(4, result.TotalAdvertises); // Exclude deleted
            Assert.Equal(1, result.NotStartedAdvertises);
            Assert.Equal(2, result.ActiveAdvertises);
            Assert.Equal(1, result.CompletedAdvertises); // Exclude deleted
        }
    }
}
