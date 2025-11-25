namespace ExpenseAssistant.Tests.Application.BackgroundJob
{
    public class CheckBudgetTimeJobTests : BaseTest
    {
        private static BudgetUtil CreateUtil(DatabaseContext context, Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Budget>()).Returns(new GenericRepository<Budget>(context));
            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<BudgetUtil>>();
            return new BudgetUtil(loggerMock.Object, uowMock.Object);
        }

        [Fact]
        public async Task Invoke_ShouldNotRun_WhenHourNotZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckBudgetTimeJob>>();
            var util = MockingHelper.CreateMock<IBudgetUtil>();

            // Fake giờ 5h sáng UTC+0 (tương đương 13h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 5, 0, 0, TimeSpan.Zero));

            var job = new CheckBudgetTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckAndUpdateStatus(), Times.Never());
        }

        [Fact]
        public async Task Invoke_ShouldCallUtil_WhenHourIsZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckBudgetTimeJob>>();
            var util = MockingHelper.CreateMock<IBudgetUtil>();

            // Fake giờ 18h tối UTC+0 (tương đương 1h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 17, 0, 0, TimeSpan.Zero));

            var job = new CheckBudgetTimeJob(logger.Object, util.Object, fakeTime);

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
            var user = UserFactory.CreateDefault();

            var b1 = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = BudgetStatus.Active.ToString(),
                User = user
            };
            var b2 = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-2),
                Status = BudgetStatus.Active.ToString(),
                User = user
            };

            await context.Budgets.AddRangeAsync(b1, b2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedBudgets = await context.Budgets.ToListAsync();
            Assert.All(updatedBudgets, b => Assert.Equal(BudgetStatus.Completed.ToString(), b?.Status));
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldMarkActive_WhenWithinStartAndEndDate()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var user = UserFactory.CreateDefault();

            var b1 = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                Status = BudgetStatus.NotStarted.ToString(),
                User = user
            };
            var b2 = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-2),
                EndDate = DateTime.UtcNow.AddDays(2),
                Status = BudgetStatus.NotStarted.ToString(),
                User = user
            };

            await context.Budgets.AddRangeAsync(b1, b2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedBudgets = await context.Budgets.ToListAsync();
            Assert.All(updatedBudgets, b => Assert.Equal(BudgetStatus.Active.ToString(), b?.Status));
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldUpdateCorrectly_WhenMixedDates()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var user = UserFactory.CreateDefault();

            var budgetCompleted = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = BudgetStatus.Active.ToString(),
                User = user
            };
            var budgetActive = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(2),
                Status = BudgetStatus.NotStarted.ToString(),
                User = user
            };

            await context.Budgets.AddRangeAsync(budgetCompleted, budgetActive);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedCompleted = await context.Budgets.FindAsync(budgetCompleted.Id);
            var updatedActive = await context.Budgets.FindAsync(budgetActive.Id);

            Assert.Equal(BudgetStatus.Completed.ToString(), updatedCompleted?.Status);
            Assert.Equal(BudgetStatus.Active.ToString(), updatedActive?.Status);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldIgnoreDeletedBudgets()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var user = UserFactory.CreateDefault();

            var budgetDeleted = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = BudgetStatus.Active.ToString(),
                DeletedTime = DateTime.UtcNow,
                User = user
            };
            var budgetActive = new Budget
            {
                Id = Guid.NewGuid(),
                Amount = 100000,
                AmountUsed = 0,
                CategoryId = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                Status = BudgetStatus.NotStarted.ToString(),
                User = user
            };

            await context.Budgets.AddRangeAsync(budgetDeleted, budgetActive);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            await util.CheckAndUpdateStatus();

            var updatedDeleted = await context.Budgets.FindAsync(budgetDeleted.Id);
            var updatedActive = await context.Budgets.FindAsync(budgetActive.Id);

            Assert.Equal(BudgetStatus.Active.ToString(), updatedActive?.Status);
            Assert.Equal(BudgetStatus.Active.ToString(), updatedDeleted?.Status); // Deleted budgets không bị update
            Assert.NotNull(updatedDeleted?.DeletedTime); // DeletedTime vẫn còn
        }
    }
}
