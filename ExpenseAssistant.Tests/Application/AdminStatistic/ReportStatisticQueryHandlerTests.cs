namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class ReportStatisticQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnCorrectReportStatistics()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var users = new[]
            {
                UserFactory.CreateDefault(),
                UserFactory.CreateDefault(),
            };
            await context.Users.AddRangeAsync(users);

            var reports = new[]
            {
                ReportFactory.CreatePending(
                    users[0].Id,
                    Guid.NewGuid()
                ),
                ReportFactory.CreateApproved(
                    users[1].Id,
                    Guid.NewGuid()
                ),
                ReportFactory.CreateRejected(
                    users[0].Id,
                    Guid.NewGuid()
                )
            };

            await context.Reports.AddRangeAsync(reports);
            await context.SaveChangesAsync();

            var handler = new ReportStatisticQueryHandler(
                new Logger<ReportStatisticQueryHandler>(new LoggerFactory()),
                new UnitOfWork(context)
            );

            var query = new ReportStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Equal(3, result.TotalReports);
            Assert.Equal(2, result.ResolvedReports);  // 3 total - 2 pending = 1 resolved
            Assert.Equal(1, result.UnresolvedReports);
        }

        [Fact]
        public async Task Handle_ShouldReturnZero_WhenNoReports()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = new ReportStatisticQueryHandler(
                new Logger<ReportStatisticQueryHandler>(new LoggerFactory()),
                new UnitOfWork(context)
            );

            var query = new ReportStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Equal(0, result.TotalReports);
            Assert.Equal(0, result.ResolvedReports);
            Assert.Equal(0, result.UnresolvedReports);
        }
    }
}
