using ExpenseAssistant.Domain.Events;

namespace ExpenseAssistant.Tests.Application.Utils
{
    public class BudgetUtilTests : BaseTest
    {
        private static BudgetUtil CreateUtil(DatabaseContext context, Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Budget>()).Returns(new GenericRepository<Budget>(context));
            uowMock.Setup(u => u.GetRepository<User>()).Returns(new GenericRepository<User>(context));
            uowMock.Setup(u => u.SaveAsync()).Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<BudgetUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);
            var fireBaseService = new Mock<IFirebaseService>();
            var categoryUtil = new Mock<ICategoryUtil>();
            return new BudgetUtil(loggerMock.Object, uowMock.Object, timeProviderMock.Object, fireBaseService.Object, categoryUtil.Object);
        }

        [Fact]
        public async Task CheckBudgetAsync_ShouldUpdateAndReturnNotification_WhenOverBudget()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Amount = 100,
                AmountUsed = 90,
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(5)
            };

            var user = UserFactory.CreateDefault();
            user.Id = budget.UserId;
            user.UserDevices = new List<UserDevice>
            {
                new() { DeviceToken = "token-1" }
            };

            context.Set<Budget>().Add(budget);
            context.Set<User>().Add(user);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            var util = CreateUtil(context, uowMock);

            var transactionEvent = new TransactionCreatedEvent(
                categoryId: budget.CategoryId,
                userId: budget.UserId,
                amount: 20,
                transactionDate: DateTime.Today
            );

            var (users, messages) = await util.CheckBudgetAsync(transactionEvent);

            // ✅ ASSERT
            budget.AmountUsed.Should().Be(110);
            users.Should().Contain("token-1");
            Assert.Equal("Bạn đã chi tiêu vượt quá ngân sách.", messages.Values.First());
        }

        [Fact]
        public async Task CheckBudgetAsync_ShouldUpdateAndReturnNotification_When90PercentBudget()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Amount = 100,
                AmountUsed = 70,
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(5)
            };

            var user = UserFactory.CreateDefault();
            user.Id = budget.UserId;
            user.UserDevices = new List<UserDevice>
            {
                new() { DeviceToken = "token-1" }
            };

            context.Set<Budget>().Add(budget);
            context.Set<User>().Add(user);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            var util = CreateUtil(context, uowMock);

            var transactionEvent = new TransactionCreatedEvent(
                categoryId: budget.CategoryId,
                userId: budget.UserId,
                amount: 20,
                transactionDate: DateTime.Today
            );

            var (users, messages) = await util.CheckBudgetAsync(transactionEvent);

            // ✅ ASSERT
            budget.AmountUsed.Should().Be(90);
            users.Should().Contain("token-1");
            Assert.Equal("Bạn sắp chi tiêu vượt quá ngân sách rồi!", messages.Values.First());
        }

        [Fact]
        public async Task CheckBudgetAsync_ShouldUpdateAndReturnNotification_When50PercentBudget()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Amount = 100,
                AmountUsed = 30,
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(5)
            };

            var user = UserFactory.CreateDefault();
            user.Id = budget.UserId;
            user.UserDevices = new List<UserDevice>
            {
                new() { DeviceToken = "token-1" }
            };

            context.Set<Budget>().Add(budget);
            context.Set<User>().Add(user);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            var util = CreateUtil(context, uowMock);

            var transactionEvent = new TransactionCreatedEvent(
                categoryId: budget.CategoryId,
                userId: budget.UserId,
                amount: 20,
                transactionDate: DateTime.Today
            );

            var (users, messages) = await util.CheckBudgetAsync(transactionEvent);

            // ✅ ASSERT
            budget.AmountUsed.Should().Be(50);
            users.Should().Contain("token-1");
            Assert.Equal("Bạn đã chi tiêu được nửa ngân sách.", messages.Values.First());
        }

        [Fact]
        public async Task CheckBudgetAsync_ShouldNotSendNotification_WhenNotOverBudget()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Amount = 100,
                AmountUsed = 30,
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(1)
            };

            context.Set<Budget>().Add(budget);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            var util = CreateUtil(context, uowMock);

            var transactionEvent = new TransactionCreatedEvent(
                categoryId: budget.CategoryId,
                userId: budget.UserId,
                amount: 10,
                transactionDate: DateTimeOffset.Now
            );

            var (users, messages) = await util.CheckBudgetAsync(transactionEvent);

            users.Should().BeEmpty();
            messages.Should().BeEmpty();
        }

        [Fact]
        public async Task CheckBudgetAsync_ShouldReturnEmpty_WhenNoBudgetFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            var util = CreateUtil(context, uowMock);


            var transactionEvent = new TransactionCreatedEvent(
                categoryId: Guid.NewGuid(),
                userId: Guid.NewGuid(),
                amount: 20,
                transactionDate: DateTimeOffset.Now
            );


            var (users, messages) = await util.CheckBudgetAsync(transactionEvent);

            users.Should().BeEmpty();
            messages.Should().BeEmpty();
        }

        [Fact]
        public async Task CheckBudgetAsync_ShouldThrowBaseException_WhenSaveFails()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Amount = 100,
                AmountUsed = 90,
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(1)
            };

            context.Set<Budget>().Add(budget);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Budget>()).Returns(new GenericRepository<Budget>(context));
            uowMock.Setup(u => u.GetRepository<User>()).Returns(new GenericRepository<User>(context));
            uowMock.Setup(u => u.GetRepository<Budget>()).Returns(new GenericRepository<Budget>(context));
            uowMock.Setup(u => u.SaveAsync()).ThrowsAsync(new Exception("DB Error"));
            var loggerMock = new Mock<ILogger<BudgetUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            var fireBaseService = new Mock<IFirebaseService>();
            var categoryUtil = new Mock<ICategoryUtil>();

            var util = new BudgetUtil(loggerMock.Object, uowMock.Object, timeProviderMock.Object, fireBaseService.Object, categoryUtil.Object);

            var transactionEvent = new TransactionCreatedEvent(
                categoryId: budget.CategoryId,
                userId: budget.UserId,
                amount: 20,
                transactionDate: DateTimeOffset.Now
            );

            var act = async () => await util.CheckBudgetAsync(transactionEvent);

            await act.Should().ThrowAsync<BaseException>()
                .Where(e => e.ErrorCode == StatusCodes.Status500InternalServerError);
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
