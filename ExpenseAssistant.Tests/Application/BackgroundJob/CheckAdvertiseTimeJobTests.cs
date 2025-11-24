namespace ExpenseAssistant.Tests.Application.BackgroundJob
{
    public class CheckAdvertiseTimeJobTests : BaseTest
    {
        private static AdvertiseUtil CreateUtil(DatabaseContext context, Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Advertise>()).Returns(new GenericRepository<Advertise>(context));
            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<AdvertiseUtil>>();
            return new AdvertiseUtil(uowMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task Invoke_ShouldNotRun_WhenHourNotZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckAdvertiseTimeJob>>();
            var util = MockingHelper.CreateMock<IAdvertiseUtil>();

            // Fake giờ 5h sáng UTC+0 (tương đương 13h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 5, 0, 0, TimeSpan.Zero));

            var job = new CheckAdvertiseTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckAndUpdateStatus(), Times.Never());
        }

        [Fact]
        public async Task Invoke_ShouldCallUtil_WhenHourIsZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckAdvertiseTimeJob>>();
            var util = MockingHelper.CreateMock<IAdvertiseUtil>();

            // Fake giờ 18h tối UTC+0 (tương đương 1h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 17, 0, 0, TimeSpan.Zero));

            var job = new CheckAdvertiseTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckAndUpdateStatus(), Times.Once());
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldMarkCompleted_WhenEndDatePassed()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var ad1 = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "Ad1",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(-1),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.Active.ToString()
            };
            var ad2 = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "Ad2",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-2),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.Active.ToString()
            };

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedAds = await context.Advertises.ToListAsync();
            Assert.All(updatedAds, ad => Assert.Equal(AdvertiseStatus.Completed.ToString(), ad?.Status));
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldMarkActive_WhenWithinStartAndEndDate()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var ad1 = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "Ad1",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.NotStarted.ToString()
            };
            var ad2 = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "Ad2",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-2),
                EndDate = DateTime.UtcNow.AddDays(2),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.NotStarted.ToString()
            };

            await context.Advertises.AddRangeAsync(ad1, ad2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedAds = await context.Advertises.ToListAsync();
            Assert.All(updatedAds, ad => Assert.Equal(AdvertiseStatus.Active.ToString(), ad?.Status));
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldUpdateCorrectly_WhenMixedDates()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var adCompleted = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "CompletedAd",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.Active.ToString()
            };
            var adActive = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "ActiveAd",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(2),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.NotStarted.ToString()
            };

            await context.Advertises.AddRangeAsync(adCompleted, adActive);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedCompletedAd = await context.Advertises.FindAsync(adCompleted.Id);
            var updatedActiveAd = await context.Advertises.FindAsync(adActive.Id);

            Assert.Equal(AdvertiseStatus.Completed.ToString(), updatedCompletedAd?.Status);
            Assert.Equal(AdvertiseStatus.Active.ToString(), updatedActiveAd?.Status);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldIgnoreDeletedAdvertises()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var adDeleted = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "DeletedAd",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = AdvertiseStatus.Active.ToString(),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                DeletedTime = DateTime.UtcNow
            };
            var adActive = new Advertise
            {
                Id = Guid.NewGuid(),
                Title = "ActiveAd",
                Description = "Test",
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                RedirectUrl = "http://old.com",
                ImageUrl = "https://fakeurl.com/image.jpg",
                Status = AdvertiseStatus.NotStarted.ToString()
            };

            await context.Advertises.AddRangeAsync(adDeleted, adActive);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedDeletedAd = await context.Advertises.FindAsync(adDeleted.Id);
            var updatedActiveAd = await context.Advertises.FindAsync(adActive.Id);

            Assert.Equal(AdvertiseStatus.Active.ToString(), updatedActiveAd?.Status);
            Assert.Equal(AdvertiseStatus.Active.ToString(), updatedDeletedAd?.Status); // Deleted ads should remain unchanged
            Assert.NotNull(updatedDeletedAd?.DeletedTime); // DeletedTime vẫn còn
        }
    }
}
