namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class DashboardStatisticQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnCorrectStatistics_WithData()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var now = DateTimeOffset.UtcNow;

            // Seed users
            var users = new[]
            {
                UserFactory.CreateDefault(),
                UserFactory.CreateDefault(),
            };
            await context.Users.AddRangeAsync(users);

            // Seed advertises
            var advertises = new[]
            {
                AdvertiseFactory.CreateDefault(AdvertiseStatus.Active.ToString()),
                AdvertiseFactory.CreateDefault(AdvertiseStatus.NotStarted.ToString()),
                AdvertiseFactory.CreateDefault(AdvertiseStatus.Completed.ToString()),
            };
            await context.Advertises.AddRangeAsync(advertises);

            // Seed subscriptions/memberships
            var subscriptions = new[]
            {
                SubscriptionFactory.CreatePremium(), //99k
                SubscriptionFactory.CreatePro(), //199k
            };
            await context.Subscriptions.AddRangeAsync(subscriptions);

            var memberships = new[]
            {
                new Membership { 
                    Id = Guid.NewGuid(), 
                    CreatedTime = now, 
                    SubscriptionId = subscriptions[0].Id, 
                    Subscription = subscriptions[0],
                    StartDate = now,
                    EndDate = now.AddMonths(1)
                },
                new Membership { 
                    Id = Guid.NewGuid(), 
                    CreatedTime = now.AddDays(1), 
                    SubscriptionId = subscriptions[1].Id, 
                    Subscription = subscriptions[1],
                    StartDate = now,
                    EndDate = now.AddMonths(1)
                }
            };
            await context.Memberships.AddRangeAsync(memberships);

            // Seed blogs
            var blogs = new[]
            {
                BlogFactory.CreateDefault(isPublished: true),
                BlogFactory.CreateDefault(isPublished: false),
            };
            await context.Blogs.AddRangeAsync(blogs);

            var reportTypes = new List<ReportType>()
            {
                ReportTypeFactory.CreateDefault("Hỗ trợ", "Hỗ trợ kỹ thuật"),
                ReportTypeFactory.CreateDefault("Báo cáo", "Báo cáo lỗi hệ thống")
            };

            await context.AddRangeAsync(reportTypes);

            // Seed reports
            var reports = new[]
            {
                ReportFactory.CreatePending(
                    users[0].Id,
                    reportTypes[0].Id
                ),
                ReportFactory.CreateApproved(
                    users[1].Id,
                    reportTypes[1].Id
                )
            };

            reports[0].Title = "Report 1";
            reports[1].Title = "Report 2";

            await context.Reports.AddRangeAsync(reports);

            await context.SaveChangesAsync();

            var handler = new DashboardStatisticQueryHandler(
                new Logger<DashboardStatisticQueryHandler>(new LoggerFactory()),
                new UnitOfWork(context)
            );

            var query = new DashboardStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Equal(users.Length, result.TotalNewUsersInMonth);
            Assert.Equal(1, result.TotalActiveAdvertise);
            Assert.Equal(subscriptions.Sum(s => s.Price), result.TotalRevenueInMonth);
            Assert.Equal(blogs.Count(b => b.IsPublished), result.TotalPublishedBlogs);

            // RevenueInMonth: should have all days in current month
            Assert.Equal(DateTime.DaysInMonth(now.Year, now.Month), result.RevenueInMonth.Count);

            // RecentReports: only 5 latest
            Assert.Equal(reports.Length, result.RecentReports.Count);
            Assert.Contains(result.RecentReports, r => r.Title == "Report 1");
            Assert.Contains(result.RecentReports, r => r.Title == "Report 2");
        }

        [Fact]
        public async Task Handle_ShouldReturnZero_WhenDatabaseIsEmpty()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = new DashboardStatisticQueryHandler(
                new Logger<DashboardStatisticQueryHandler>(new LoggerFactory()),
                new UnitOfWork(context)
            );

            var query = new DashboardStatisticQuery();

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Equal(0, result.TotalNewUsersInMonth);
            Assert.Equal(0, result.TotalActiveAdvertise);
            Assert.Equal(0, result.TotalRevenueInMonth);
            Assert.Equal(0, result.TotalPublishedBlogs);
            Assert.Equal(DateTime.DaysInMonth(DateTime.UtcNow.Year, DateTime.UtcNow.Month), result.RevenueInMonth.Count);
            Assert.Empty(result.RecentReports);
        }
    }
}
