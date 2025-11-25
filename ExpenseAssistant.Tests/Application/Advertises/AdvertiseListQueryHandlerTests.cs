namespace ExpenseAssistant.Tests.Application.Advertises
{
    public class AdvertiseListQueryHandlerTests : BaseTest
    {
        private static AdvertiseListQueryHandler CreateHandler(DatabaseContext context)
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Advertise>()).Returns(new GenericRepository<Advertise>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.RollBack()).Verifiable();

            uowMock.Setup(u => u.SaveAsync())
                .Returns(async () =>
                {
                    await context.SaveChangesAsync();
                });

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m =>
                m.Map<BasePaginatedList<GetAdvertiseListResponse>>(It.IsAny<BasePaginatedList<Advertise>>())
            ).Returns((BasePaginatedList<Advertise> src) =>
                new BasePaginatedList<GetAdvertiseListResponse>(
                    src.Items.Select(a => new GetAdvertiseListResponse
                    {
                        Id = a.Id,
                        Title = a.Title,
                        Description = a.Description,
                        Status = a.Status,
                        ClickCount = a.ClickCount,
                        CreatedTime = a.CreatedTime
                    }).ToList(),
                    src.TotalItems,
                    src.CurrentPage,
                    src.PageSize
                )
            );

            return new AdvertiseListQueryHandler(uowMock.Object, mapperMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnAllAdvertises_WhenNoFilter()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var ad1 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            var ad2 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Stopped.ToString());

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new AdvertiseListQuery(new FilterAdvertiseRequest
            {
                PageIndex = 1,
                PageSize = 10
            });

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task Handle_ShouldFilterBySearch()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var ad1 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            var ad2 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());

            ad1.Title = "Football";
            ad2.Title = "Basketball";

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new AdvertiseListQuery(new FilterAdvertiseRequest
            {
                Search = "Football",
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
            Assert.Equal("Football", result.Items[0].Title);
        }

        [Fact]
        public async Task Handle_ShouldFilterByStatus()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var ad1 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            var ad2 = AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString());

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new AdvertiseListQuery(new FilterAdvertiseRequest
            {
                Status = AdvertiseStatus.Active,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
            Assert.Equal("Active", result.Items[0].Status);
        }

        [Fact]
        public async Task Handle_ShouldFilterByDateRange()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var now = DateTimeOffset.UtcNow;

            var ad1 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            var ad2 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());

            ad1.CreatedTime = now.AddDays(-5);
            ad2.CreatedTime = now.AddDays(-1);

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new AdvertiseListQuery(new FilterAdvertiseRequest
            {
                StartDate = now.AddDays(-2).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                EndDate = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
        }

        [Fact]
        public async Task Handle_ShouldSortByClickCountDescending()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var ad1 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());
            var ad2 = AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString());

            ad1.ClickCount = 5;
            ad2.ClickCount = 10;

            ad1.Title = "Ad1";
            ad2.Title = "Ad2";

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context);
            var query = new AdvertiseListQuery(new FilterAdvertiseRequest
            {
                SortBy = AdvertiseSortBy.ClickCount,
                IsDescending = true,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(2, result.Items.Count);
            Assert.Equal("Ad2", result.Items[0].Title); // ClickCount lớn nhất lên đầu
        }

        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNoMatch()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context);
            var query = new AdvertiseListQuery(new FilterAdvertiseRequest
            {
                Search = "NotExist",
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Empty(result.Items);
        }
    }
}
