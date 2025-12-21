namespace ExpenseAssistant.Application.Handlers.AdminStatistic.RevenueStatistic
{
    public class RevenueStatisticQueryHandler : IRequestHandler<RevenueStatisticQuery, RevenueStatisticResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RevenueStatisticQueryHandler> _logger;

        public RevenueStatisticQueryHandler(IUnitOfWork unitOfWork, ILogger<RevenueStatisticQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<RevenueStatisticResponse> Handle(RevenueStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = request.Request;
                var fromDate = DateTimeHelper.ParseToUtc(filter.FromDate);
                var toDate = DateTimeHelper.ParseToUtc(filter.ToDate);

                if (!fromDate.HasValue || !toDate.HasValue)
                {
                    var now = DateTimeOffset.UtcNow;
                    var nowDate = now.UtcDateTime.Date;
                    switch (filter.PeriodType)
                    {
                        case RevenuePeriodType.Daily:
                            fromDate = new DateTimeOffset(nowDate, TimeSpan.Zero);
                            toDate = new DateTimeOffset(nowDate.AddDays(1).AddTicks(-1), TimeSpan.Zero);
                            break;
                        case RevenuePeriodType.Weekly:
                            var startOfWeek = nowDate.AddDays(-(int)now.DayOfWeek);
                            fromDate = new DateTimeOffset(startOfWeek, TimeSpan.Zero);
                            toDate = new DateTimeOffset(startOfWeek.AddDays(7).AddTicks(-1), TimeSpan.Zero);
                            break;
                        case RevenuePeriodType.Monthly:
                            fromDate = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
                            toDate = fromDate.Value.AddMonths(1).AddTicks(-1);
                            break;
                        case RevenuePeriodType.Yearly:
                            fromDate = new DateTimeOffset(now.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
                            toDate = fromDate.Value.AddYears(1).AddTicks(-1);
                            break;
                    }
                }

                var currentMemberships = await _unitOfWork.GetRepository<Membership>()
                    .Entities
                    .Where(m => !m.DeletedTime.HasValue
                        && m.CreatedTime >= fromDate.Value
                        && m.CreatedTime <= toDate.Value && m.Subscription.Price != 0)
                    .Include(m => m.Subscription)
                    .ToListAsync(cancellationToken);

                var periodDuration = toDate.Value - fromDate.Value;
                var previousFromDate = fromDate.Value - periodDuration;
                var previousToDate = fromDate.Value.AddTicks(-1);

                var previousMemberships = await _unitOfWork.GetRepository<Membership>()
                    .Entities
                    .Where(m => !m.DeletedTime.HasValue
                        && m.CreatedTime >= previousFromDate
                        && m.CreatedTime <= previousToDate && m.Subscription.Price != 0)
                    .Include(m => m.Subscription)
                    .ToListAsync(cancellationToken);

                var currentRevenue = currentMemberships.Sum(m => m.Subscription.Price);
                var previousRevenue = previousMemberships.Sum(m => m.Subscription.Price);
                var revenueChange = currentRevenue - previousRevenue;
                var revenueChangePercent = previousRevenue > 0
                    ? revenueChange / previousRevenue * 100
                    : currentRevenue > 0 ? 100 : 0;

                var currentSuccessful = currentMemberships.Count;
                var previousSuccessful = previousMemberships.Count;
                var successfulChange = currentSuccessful - previousSuccessful;
                var successfulChangePercent = previousSuccessful > 0
                    ? (decimal)successfulChange / previousSuccessful * 100
                    : currentSuccessful > 0 ? 100 : 0;

                var cardStats = new RevenueCardStats
                {
                    TotalRevenue = currentRevenue,
                    TotalRevenueChange = revenueChange >= 0
                        ? $"Tăng {revenueChange:N0} so với kỳ trước"
                        : $"Giảm {Math.Abs(revenueChange):N0} so với kỳ trước",
                    TotalRevenueChangePercent = revenueChangePercent,

                    SuccessfulTransactions = currentSuccessful,
                    SuccessfulTransactionsChange = successfulChange >= 0
                        ? $"Tăng {successfulChange} giao dịch mới so với kỳ trước"
                        : $"Giảm {Math.Abs(successfulChange)} giao dịch so với kỳ trước",
                    SuccessfulTransactionsChangePercent = successfulChangePercent
                };

                var dailyRevenues = new List<DailyRevenue>();

                var currentDate = fromDate.Value;
                var endDateDate = toDate.Value;

                if (filter.PeriodType == RevenuePeriodType.Yearly)
                {
                    while (currentDate <= endDateDate)
                    {
                        var dayRevenue = currentMemberships
                            .Where(m => m.CreatedTime.Date >= currentDate.Date && m.CreatedTime.Date <= currentDate.AddMonths(1).Date)
                            .Sum(m => m.Subscription.Price);

                        dailyRevenues.Add(new DailyRevenue
                        {
                            Date = currentDate,
                            Revenue = dayRevenue
                        });

                        currentDate = currentDate.AddMonths(1);
                    }
                } 
                else
                {
                    while (currentDate <= endDateDate)
                    {
                        var dayRevenue = currentMemberships
                            .Where(m => m.CreatedTime.Date == currentDate.Date)
                            .Sum(m => m.Subscription.Price);

                        dailyRevenues.Add(new DailyRevenue
                        {
                            Date = currentDate,
                            Revenue = dayRevenue
                        });

                        currentDate = currentDate.AddDays(1);
                    }
                }

                var maxRevenue = dailyRevenues.Any()
                    ? dailyRevenues.Max(d => d.Revenue)
                    : 0m;

                var revenueChart = new RevenueChartData
                {
                    MaxRevenue = maxRevenue,
                    DailyRevenues = dailyRevenues
                };

                var packageRevenues = currentMemberships
                    .GroupBy(m => new { m.SubscriptionId, m.Subscription.Name })
                    .Select(g => new
                    {
                        g.Key.SubscriptionId,
                        g.Key.Name,
                        Revenue = g.Sum(m => m.Subscription.Price)
                    })
                    .ToList();

                var totalPackageRevenue = packageRevenues.Sum(p => p.Revenue);

                var packageChartData = new PackageChartData
                {
                    PackageRevenues = packageRevenues.Select(p => new PackageRevenue
                    {
                        SubscriptionId = p.SubscriptionId,
                        PackageName = p.Name,
                        Revenue = p.Revenue,
                        Percentage = totalPackageRevenue > 0
                            ? p.Revenue / totalPackageRevenue * 100
                            : 0
                    }).ToList()
                };

                return new RevenueStatisticResponse
                {
                    CardStats = cardStats,
                    RevenueChart = revenueChart,
                    PackageChart = packageChartData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting revenue statistics.");
                throw;
            }
        }
    }
}

