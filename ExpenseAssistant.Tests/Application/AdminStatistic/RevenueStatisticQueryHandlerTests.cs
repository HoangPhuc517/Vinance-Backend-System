using ExpenseAssistant.Application.Handlers.AdminStatistic.RevenueStatistic;

namespace ExpenseAssistant.Tests.Application.AdminStatistic
{
    public class RevenueStatisticQueryHandlerTests : BaseTest
    {
        private readonly RevenueStatisticQueryHandler _handler;

        public RevenueStatisticQueryHandlerTests()
        {
            _handler = new RevenueStatisticQueryHandler(UnitOfWork, CreateLogger<RevenueStatisticQueryHandler>());
        }

        [Fact]
        public async Task Handle_WithValidDateRange_ReturnsCorrectStatistics()
        {
            var fromDate = new DateTimeOffset(2024, 11, 1, 0, 0, 0, TimeSpan.Zero);
            var toDate = new DateTimeOffset(2024, 11, 30, 23, 59, 59, TimeSpan.Zero);

            var premiumSubscription = SubscriptionFactory.CreatePremium();
            var proSubscription = SubscriptionFactory.CreatePro();

            await Context.Subscriptions.AddRangeAsync(premiumSubscription, proSubscription);

            var user = UserFactory.CreateDefault();
            await Context.Users.AddAsync(user);

            var currentMemberships = MembershipFactory.CreateMany(user, premiumSubscription, 2, fromDate.AddDays(1))
                .Concat(MembershipFactory.CreateMany(user, proSubscription, 1, fromDate.AddDays(2)))
                .ToList();

            var previousMemberships = MembershipFactory.CreateMany(
                user, premiumSubscription, 1, fromDate.AddMonths(-1).AddDays(-10));

            await Context.Memberships.AddRangeAsync(currentMemberships);
            await Context.Memberships.AddRangeAsync(previousMemberships);
            await SaveAndClearAsync();

            var request = new RevenueStatisticRequest
            {
                FromDate = "01/11/2024",
                ToDate = "30/11/2024",
                PeriodType = RevenuePeriodType.Monthly
            };

            var query = new RevenueStatisticQuery(request);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.CardStats.Should().NotBeNull();
            result.RevenueChart.Should().NotBeNull();
            result.PackageChart.Should().NotBeNull();

            var expectedRevenue = currentMemberships.Sum(m => m.Subscription.Price);
            result.CardStats.TotalRevenue.Should().Be(expectedRevenue);
            result.CardStats.SuccessfulTransactions.Should().Be(currentMemberships.Count);
            result.PackageChart.PackageRevenues.Should().HaveCount(2);
        }

        [Fact]
        public async Task Handle_WithDailyPeriodType_SetsCorrectDateRange()
        {
            var request = new RevenueStatisticRequest
            {
                PeriodType = RevenuePeriodType.Daily
            };

            var query = new RevenueStatisticQuery(request);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.RevenueChart.DailyRevenues.Should().HaveCount(1);
        }

        [Fact]
        public async Task Handle_WithNoMemberships_ReturnsZeroStatistics()
        {
            var request = new RevenueStatisticRequest
            {
                FromDate = "01/11/2024",
                ToDate = "30/11/2024",
                PeriodType = RevenuePeriodType.Monthly
            };

            var query = new RevenueStatisticQuery(request);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.CardStats.TotalRevenue.Should().Be(0);
            result.CardStats.SuccessfulTransactions.Should().Be(0);
            result.RevenueChart.MaxRevenue.Should().Be(0);
            result.PackageChart.PackageRevenues.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WithWeeklyPeriodType_SetsCorrectDateRange()
        {
            var request = new RevenueStatisticRequest
            {
                PeriodType = RevenuePeriodType.Weekly
            };

            var query = new RevenueStatisticQuery(request);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.RevenueChart.DailyRevenues.Should().HaveCount(7);
        }

        [Fact]
        public async Task Handle_WithYearlyPeriodType_SetsCorrectDateRange()
        {
            var request = new RevenueStatisticRequest
            {
                PeriodType = RevenuePeriodType.Yearly
            };

            var query = new RevenueStatisticQuery(request);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.RevenueChart.DailyRevenues.Should().HaveCountGreaterThan(300);
        }
    }
}

