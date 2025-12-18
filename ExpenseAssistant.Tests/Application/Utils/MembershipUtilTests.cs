namespace ExpenseAssistant.Tests.Application.Utils
{
    public class MembershipUtilTests : BaseTest
    {
        private static MembershipUtil CreateUtil(
            DatabaseContext context,
            Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<Membership>())
                .Returns(new GenericRepository<Membership>(context));

            uowMock.Setup(u => u.SaveAsync())
                .Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<MembershipUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            return new MembershipUtil(uowMock.Object, loggerMock.Object, timeProviderMock.Object, firebaseServiceMock.Object);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldDeactivateExpiredMemberships()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            var subscription = SubscriptionFactory.CreatePro();
            await context.Subscriptions.AddAsync(subscription);

            var expired = MembershipFactory.Create(user, subscription);

            expired.EndDate = DateTime.UtcNow.AddDays(-1);
            expired.IsActive = true;

            var notExpired = MembershipFactory.Create(user, subscription);

            notExpired.EndDate = DateTime.UtcNow.AddDays(5);
            notExpired.IsActive = true;

            await context.Memberships.AddRangeAsync(expired, notExpired);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.CheckAndUpdateStatus();

            // Assert
            var updatedExpired = await context.Memberships.FindAsync(expired.Id);
            var updatedNotExpired = await context.Memberships.FindAsync(notExpired.Id);

            Assert.False(updatedExpired?.IsActive);
            Assert.True(updatedNotExpired?.IsActive);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldDoNothing_WhenNoExpiredMembership()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            var subscription = SubscriptionFactory.CreatePro();
            await context.Subscriptions.AddAsync(subscription);

            var membership = MembershipFactory.Create(user, subscription);

            membership.EndDate = DateTime.UtcNow.AddDays(10);
            membership.IsActive = true;

            await context.Memberships.AddAsync(membership);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.CheckAndUpdateStatus();

            // Assert
            var updated = await context.Memberships.FindAsync(membership.Id);
            Assert.True(updated?.IsActive);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldIgnoreDeletedMemberships()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            var subscription = SubscriptionFactory.CreatePro();
            await context.Subscriptions.AddAsync(subscription);

            var deleted = MembershipFactory.Create(user, subscription);

            deleted.EndDate = DateTime.UtcNow.AddDays(-5);
            deleted.IsActive = true;
            deleted.DeletedTime = DateTime.UtcNow;

            await context.Memberships.AddAsync(deleted);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.CheckAndUpdateStatus();

            // Assert
            var updated = await context.Memberships.FindAsync(deleted.Id);
            Assert.True(updated?.IsActive);
            Assert.NotNull(updated?.DeletedTime);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldThrowBaseException_WhenDbFails()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<Membership>())
                .Throws(new Exception("DB Failed"));

            var loggerMock = new Mock<ILogger<MembershipUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            var util = new MembershipUtil(uowMock.Object, loggerMock.Object, timeProviderMock.Object, firebaseServiceMock.Object);

            // Act
            var act = async () => await util.CheckAndUpdateStatus();

            // Assert
            await act.Should().ThrowAsync<BaseException>();
        }
    }
}