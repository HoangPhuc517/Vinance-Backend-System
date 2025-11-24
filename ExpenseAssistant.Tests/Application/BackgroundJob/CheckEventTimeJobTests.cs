namespace ExpenseAssistant.Tests.Application.BackgroundJob
{
    public class CheckEventTimeJobTests : BaseTest
    {
        private static EventUtil CreateUtil(DatabaseContext context, Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Event>()).Returns(new GenericRepository<Event>(context));
            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<EventUtil>>();
            return new EventUtil(uowMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task Invoke_ShouldNotRun_WhenHourNotZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckEventTimeJob>>();
            var util = MockingHelper.CreateMock<IEventUtil>();

            // Fake giờ 5h sáng UTC+0 (tương đương 13h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 5, 0, 0, TimeSpan.Zero));

            var job = new CheckEventTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckAndUpdateStatus(), Times.Never());
        }

        [Fact]
        public async Task Invoke_ShouldCallUtil_WhenHourIsZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckEventTimeJob>>();
            var util = MockingHelper.CreateMock<IEventUtil>();

            // Fake giờ 18h tối UTC+0 (tương đương 1h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 17, 0, 0, TimeSpan.Zero));

            var job = new CheckEventTimeJob(logger.Object, util.Object, fakeTime);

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

            var e1 = new Event
            {
                Id = Guid.NewGuid(),
                Name = "Event1",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = EventStatus.Active.ToString()
            };
            var e2 = new Event
            {
                Id = Guid.NewGuid(),
                Name = "Event2",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-2),
                Status = EventStatus.Active.ToString()
            };

            await context.Events.AddRangeAsync(e1, e2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedEvents = await context.Events.ToListAsync();
            Assert.All(updatedEvents, e => Assert.Equal(EventStatus.Completed.ToString(), e.Status));
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldMarkActive_WhenWithinStartAndEndDate()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var e1 = new Event
            {
                Id = Guid.NewGuid(),
                Name = "Event1",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                Status = EventStatus.NotStarted.ToString()
            };
            var e2 = new Event
            {
                Id = Guid.NewGuid(),
                Name = "Event2",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-2),
                EndDate = DateTime.UtcNow.AddDays(2),
                Status = EventStatus.NotStarted.ToString()
            };

            await context.Events.AddRangeAsync(e1, e2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedEvents = await context.Events.ToListAsync();
            Assert.All(updatedEvents, e => Assert.Equal(EventStatus.Active.ToString(), e.Status));
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldUpdateCorrectly_WhenMixedDates()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var eventCompleted = new Event
            {
                Id = Guid.NewGuid(),
                Name = "CompletedEvent",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = EventStatus.Active.ToString()
            };
            var eventActive = new Event
            {
                Id = Guid.NewGuid(),
                Name = "ActiveEvent",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(2),
                Status = EventStatus.NotStarted.ToString()
            };

            await context.Events.AddRangeAsync(eventCompleted, eventActive);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedCompleted = await context.Events.FindAsync(eventCompleted.Id);
            var updatedActive = await context.Events.FindAsync(eventActive.Id);

            Assert.Equal(EventStatus.Completed.ToString(), updatedCompleted?.Status);
            Assert.Equal(EventStatus.Active.ToString(), updatedActive?.Status);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldIgnoreDeletedEvents()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var eventDeleted = new Event
            {
                Id = Guid.NewGuid(),
                Name = "DeletedEvent",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = EventStatus.Active.ToString(),
                DeletedTime = DateTime.UtcNow
            };
            var eventActive = new Event
            {
                Id = Guid.NewGuid(),
                Name = "ActiveEvent",
                Amount = 0,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                Status = EventStatus.NotStarted.ToString()
            };

            await context.Events.AddRangeAsync(eventDeleted, eventActive);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedDeleted = await context.Events.FindAsync(eventDeleted.Id);
            var updatedActive = await context.Events.FindAsync(eventActive.Id);

            Assert.Equal(EventStatus.Active.ToString(), updatedActive?.Status);
            Assert.Equal(EventStatus.Active.ToString(), updatedDeleted?.Status); // Deleted events không bị update
            Assert.NotNull(updatedDeleted?.DeletedTime);
        }
    }
}
