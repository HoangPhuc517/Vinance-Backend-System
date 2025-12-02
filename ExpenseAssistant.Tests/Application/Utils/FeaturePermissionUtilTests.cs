namespace ExpenseAssistant.Tests.Application.Utils
{
	public class FeaturePermissionUtilTests : BaseTest
    {
        private static FeaturePermissionUtil CreateUtil(
            DatabaseContext context,
            Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<Membership>())
                .Returns(new GenericRepository<Membership>(context));

            uowMock.Setup(u => u.GetRepository<Subscription>())
                .Returns(new GenericRepository<Subscription>(context));

            uowMock.Setup(u => u.SaveAsync())
                .Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<FeaturePermissionUtil>>();

            return new FeaturePermissionUtil(uowMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnTrue_WhenFeatureIsEnabledInBasicSubscription()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.ManualExpenseTracking);

            // Assert
            Assert.True(hasPermission);
            Assert.Null(errorMessage);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnTrue_WhenUsageIsBelowLimit()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);
            membership.BudgetUsageCount = 1; // Chỉ dùng 1, limit là 2

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.BudgetLimit);

            // Assert
            Assert.True(hasPermission);
            Assert.Null(errorMessage);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnFalse_WhenUsageExceedsLimit()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);
            membership.BudgetUsageCount = 2; // Đã đạt limit

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.BudgetLimit);

            // Assert
            Assert.False(hasPermission);
            Assert.NotNull(errorMessage);
            Assert.Contains("đã sử dụng hết", errorMessage);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnFalse_WhenMembershipIsNotActive()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription, isActive: false);

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            // GetActiveMembershipAsync filters by IsActive == true, so inactive membership will return null
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.ManualExpenseTracking);

            // Assert
            Assert.False(hasPermission);
            Assert.NotNull(errorMessage);
            Assert.Contains("chưa có gói đăng ký", errorMessage);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnFalse_WhenFeatureNotInSubscription()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.OcrExpense);

            // Assert
            Assert.False(hasPermission);
            Assert.NotNull(errorMessage);
            Assert.Contains("không có trong gói", errorMessage);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnTrue_WhenProHasUnlimitedBudget()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreatePro();
            var membership = MembershipFactory.Create(user, subscription);
            membership.BudgetUsageCount = 100; // Vẫn được vì unlimited

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.BudgetLimit);

            // Assert
            Assert.True(hasPermission);
            Assert.Null(errorMessage);
        }

        [Fact]
        public async Task IncrementFeatureUsageAsync_ShouldIncrementOcrUsageCount()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreatePremium();
            var membership = MembershipFactory.Create(user, subscription);
            membership.OcrUsageCount = 5;

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.IncrementFeatureUsageAsync(user.Id, FeatureType.OcrExpense);
            await context.SaveChangesAsync();

            // Assert
            var updated = await context.Memberships.FindAsync(membership.Id);
            Assert.NotNull(updated);
            Assert.Equal(6, updated.OcrUsageCount);
        }

        [Fact]
        public async Task IncrementFeatureUsageAsync_ShouldIncrementBudgetUsageCount()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);
            membership.BudgetUsageCount = 1;

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.IncrementFeatureUsageAsync(user.Id, FeatureType.BudgetLimit);
            await context.SaveChangesAsync();

            // Assert
            var updated = await context.Memberships.FindAsync(membership.Id);
            Assert.NotNull(updated);
            Assert.Equal(2, updated.BudgetUsageCount);
        }

        [Fact]
        public async Task IncrementFeatureUsageAsync_ShouldIncrementCategoryUsageCount()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);
            membership.CategoryUsageCount = 3;

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.IncrementFeatureUsageAsync(user.Id, FeatureType.CategoryLimit);
            await context.SaveChangesAsync();

            // Assert
            var updated = await context.Memberships.FindAsync(membership.Id);
            Assert.NotNull(updated);
            Assert.Equal(4, updated.CategoryUsageCount);
        }

        [Fact]
        public async Task GetUserMembershipInfoAsync_ShouldReturnMembershipInfo_WhenUserHasMembership()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreatePremium();
            var membership = MembershipFactory.Create(user, subscription);
            membership.OcrUsageCount = 5;
            membership.BudgetUsageCount = 2;

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var result = await util.GetUserMembershipInfoAsync(user.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(membership.Id, result.MembershipId);
            Assert.Equal(subscription.Id, result.SubscriptionId);
            Assert.Equal("Premium", result.SubscriptionName);
            Assert.True(result.IsActive);
            Assert.True(result.Features.ContainsKey(FeatureType.OcrExpense));
            Assert.Equal(5, result.Features[FeatureType.OcrExpense].CurrentUsage);
            Assert.Equal(20, result.Features[FeatureType.OcrExpense].MaxLimit);
        }

        [Fact]
        public async Task HasFeatureAsync_ShouldReturnTrue_WhenFeatureIsAvailable()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var result = await util.HasFeatureAsync(user.Id, FeatureType.ManualExpenseTracking);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task HasFeatureAsync_ShouldReturnFalse_WhenFeatureIsNotAvailable()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var result = await util.HasFeatureAsync(user.Id, FeatureType.OcrExpense);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task IncrementFeatureUsageAsync_ShouldIncrementSavingGoalUsageCount()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreateBasic();
            var membership = MembershipFactory.Create(user, subscription);
            membership.SavingGoalUsageCount = 0;

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.IncrementFeatureUsageAsync(user.Id, FeatureType.SavingsGoalLimit);
            await context.SaveChangesAsync();

            // Assert
            var updated = await context.Memberships.FindAsync(membership.Id);
            Assert.NotNull(updated);
            Assert.Equal(1, updated.SavingGoalUsageCount);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnTrue_WhenProHasUnlimitedSavingsGoal()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreatePro();
            var membership = MembershipFactory.Create(user, subscription);
            membership.SavingGoalUsageCount = 50; // Vẫn được vì unlimited

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.SavingsGoalLimit);

            // Assert
            Assert.True(hasPermission);
            Assert.Null(errorMessage);
        }

        [Fact]
        public async Task CanUseFeatureAsync_ShouldReturnTrue_WhenProHasUnlimitedOcr()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            var subscription = SubscriptionFactory.CreatePro();
            var membership = MembershipFactory.Create(user, subscription);
            membership.OcrUsageCount = 1000; // Vẫn được vì unlimited

            await context.Users.AddAsync(user);
            await context.Subscriptions.AddAsync(subscription);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var (hasPermission, errorMessage) = await util.CanUseFeatureAsync(user.Id, FeatureType.OcrExpense);

            // Assert
            Assert.True(hasPermission);
            Assert.Null(errorMessage);
        }

        [Fact]
        public async Task GetUserMembershipInfoAsync_ShouldReturnNull_WhenSubscriptionNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            // Sử dụng một subscription ID không tồn tại trong DB
            var nonExistentSubscriptionId = Guid.NewGuid();
            // Tạo membership chỉ với SubscriptionId, không có navigation property
            var membership = new MembershipBuilder()
                .WithUser(user)
                .WithSubscriptionId(nonExistentSubscriptionId)
                .WithSource("System")
                .WithIsActive(true)
                .Build();

            await context.Users.AddAsync(user);
            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            var result = await util.GetUserMembershipInfoAsync(user.Id);

            // Assert
            Assert.Null(result);
        }
    }
}

