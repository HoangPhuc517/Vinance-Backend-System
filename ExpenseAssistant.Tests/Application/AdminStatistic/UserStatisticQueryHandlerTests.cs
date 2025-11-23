namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class UserStatisticQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnCorrectUserStatistics()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var now = DateTimeOffset.UtcNow;

            var users = new[]
            {
                UserFactory.CreateDefault(),
                UserFactory.CreateDefault(),
                UserFactory.CreateDefault(),
            };

            users[0].LastAccessTime = now.AddDays(-1);
            users[0].TwoFactorEnabled = true;
            users[1].LastAccessTime = now.AddDays(-10);
            users[1].TwoFactorEnabled = false;
            users[2].LastAccessTime = now.AddDays(-100);
            users[2].TwoFactorEnabled = true;

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();

            var handler = new UserStatisticQueryHandler(
                new Logger<UserStatisticQueryHandler>(new LoggerFactory()),
                new UnitOfWork(context)
            );

            var query = new UserStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Equal(3, result.TotalUsers);
            Assert.Equal(2, result.ActiveUsers); // last 90 days
            Assert.Equal(1, result.InactiveUsers);
            Assert.Equal(2, result.Enabled2FAUsers);
        }

        [Fact]
        public async Task Handle_ShouldReturnZero_WhenNoUsers()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = new UserStatisticQueryHandler(
                new Logger<UserStatisticQueryHandler>(new LoggerFactory()),
                new UnitOfWork(context)
            );

            var query = new UserStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Equal(0, result.TotalUsers);
            Assert.Equal(0, result.ActiveUsers);
            Assert.Equal(0, result.InactiveUsers);
            Assert.Equal(0, result.Enabled2FAUsers);
        }
    }
}
