namespace ExpenseAssistant.Tests.Application.BackgroundJob
{
    public class CheckUserLastAccessTimeJobTests : BaseTest
    {
        private static UserUtil CreateUtil(DatabaseContext context, Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<User>())
                .Returns(new GenericRepository<User>(context));

            uowMock.Setup(u => u.GetRepository<PeriodicTransaction>())
                .Returns(new GenericRepository<PeriodicTransaction>(context));

            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<UserUtil>>();
            return new UserUtil(uowMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task Invoke_ShouldNotRun_WhenHourNotZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckUserLastAccessTimeJob>>();
            var util = MockingHelper.CreateMock<IUserUtil>();

            // Fake giờ 5h sáng UTC+0 (tương đương 13h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 5, 0, 0, TimeSpan.Zero));

            var job = new CheckUserLastAccessTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckUserLastAccessTime(), Times.Never());
        }

        [Fact]
        public async Task Invoke_ShouldCallUtil_WhenHourIsZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckUserLastAccessTimeJob>>();
            var util = MockingHelper.CreateMock<IUserUtil>();

            // Fake giờ 18h tối UTC+0 (tương đương 1h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 17, 0, 0, TimeSpan.Zero));

            var job = new CheckUserLastAccessTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckUserLastAccessTime(), Times.Once());
        }

        [Fact]
        public async Task CheckUserLastAccessTime_ShouldDeactivateUser_WhenLastAccessTimeMatches()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            await using var context = new DatabaseContext(options);

            var targetDate = DateTimeOffset.UtcNow.AddDays(-90);

            var user = UserFactory.CreateDefault();
            user.LastAccessTime = targetDate;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<User>())
                .Returns(new GenericRepository<User>(context));

            uowMock.Setup(u => u.GetRepository<PeriodicTransaction>())
                .Returns(new GenericRepository<PeriodicTransaction>(context));

            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<UserUtil>>();
            var util = new UserUtil(uowMock.Object, loggerMock.Object);

            await util.CheckUserLastAccessTime();

            var updatedUser = await context.Users.FindAsync(user.Id);

            Assert.False(updatedUser?.IsActive);
            uowMock.Verify(u => u.BeginTransaction(), Times.Once);
            uowMock.Verify(u => u.CommitTransaction(), Times.Once);
        }

        [Fact]
        public async Task CheckUserLastAccessTime_ShouldDeactivateUserPeriodicTransactions()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            await using var context = new DatabaseContext(options);

            var targetDate = DateTimeOffset.UtcNow.AddDays(-90);

            var user = UserFactory.CreateDefault();
            user.LastAccessTime = targetDate;

            var periodic1 = PeriodicTransactionFactory.CreateDefault(user, Guid.NewGuid());

            var periodic2 = PeriodicTransactionFactory.CreateDefault(user, Guid.NewGuid());

            await context.Users.AddAsync(user);
            await context.PeriodicTransactions.AddRangeAsync(periodic1, periodic2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckUserLastAccessTime();

            var periodicAfter = await context.PeriodicTransactions.ToListAsync();

            Assert.All(periodicAfter, p => Assert.False(p.IsActive));
        }

        [Fact]
        public async Task CheckUserLastAccessTime_ShouldNotAffectUsers_WhenLastAccessTimeDifferent()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            user.LastAccessTime = DateTimeOffset.UtcNow.AddDays(-30);

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckUserLastAccessTime();

            var updated = await context.Users.FindAsync(user.Id);

            Assert.True(updated?.IsActive);
        }

        [Fact]
        public async Task CheckUserLastAccessTime_ShouldIgnoreDeletedUsers()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
               .UseInMemoryDatabase(Guid.NewGuid().ToString())
               .Options;

            await using var context = new DatabaseContext(options);

            var targetDate = DateTimeOffset.UtcNow.AddDays(-90);

            var deletedUser = UserFactory.CreateDefault();
            deletedUser.LastAccessTime = targetDate;
            deletedUser.DeletedTime = DateTimeOffset.UtcNow;

            await context.Users.AddAsync(deletedUser);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckUserLastAccessTime();

            var updated = await context.Users.FindAsync(deletedUser.Id);

            Assert.True(updated?.IsActive);  // không bị deactivate
        }
    }
}
