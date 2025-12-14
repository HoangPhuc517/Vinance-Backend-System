namespace ExpenseAssistant.Tests.Application.Advertises
{
    public class ShowAdsForUserQueryHandlerTests : BaseTest
    {
        private static ShowAdsForUserQueryHandler CreateHandler(DatabaseContext context)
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

            var logger = MockingHelper.CreateMock<ILogger<ShowAdsForUserQueryHandler>>();

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<List<ShowAdsForUserResponse>>(It.IsAny<List<Advertise>>()))
                .Returns((List<Advertise> src) => 
                    src.Select(e => new ShowAdsForUserResponse
                    {
                        Id = e.Id,
                        Title = e.Title,
                        ImageUrl = e.ImageUrl,
                        RedirectUrl = e.RedirectUrl
                    }).ToList()
                );

            return new ShowAdsForUserQueryHandler(
                logger.Object,
                uowMock.Object,
                mapperMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnEmpty()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context);
            var query = new ShowAdsForUserQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task Handle_ShouldReturnActiveAds()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var ads = new List<Advertise>
            {
                AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString()),
                AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString()),
                AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString())
            };

            await context.Advertises.AddRangeAsync(ads);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new ShowAdsForUserQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, r => r.Id == ads[0].Id);
            Assert.Contains(result, r => r.Id == ads[^1].Id);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenAllAdsAreNotStarted()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var ads = new List<Advertise>
    {
        AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString()),
        AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString()),
        AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString())
    };

            await context.Advertises.AddRangeAsync(ads);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new ShowAdsForUserQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Empty(result);
        }

    }
}
