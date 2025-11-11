using ExpenseAssistant.Application.DTOs.Responses.AdminStatistic;
using ExpenseAssistant.Application.Queries.AdminStatistic;

namespace ExpenseAssistant.Application.Handlers.AdminStatistic
{
    public class DashboardStatisticQueryHandler(ILogger<DashboardStatisticQueryHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<DashboardStatisticQuery, DashboardStatisticResponse>
    {
        private ILogger<DashboardStatisticQueryHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<DashboardStatisticResponse> Handle(DashboardStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var now = DateTimeOffset.UtcNow;
                var startOfMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);

                var totalNewUsers = await UnitOfWork.GetRepository<User>()
                    .Entities
                    .Where(u => u.CreatedTime >= startOfMonth && !u.DeletedTime.HasValue)
                    .CountAsync();

                var totalActiveAdvertise = await UnitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(a => a.Status == AdvertiseStatus.Active.ToString() && !a.DeletedTime.HasValue)
                    .CountAsync();

                var totalRevenueInMonth = await UnitOfWork.GetRepository<Membership>()
                    .Entities
                    .Where(m => m.CreatedTime >= startOfMonth && !m.DeletedTime.HasValue)
                    .SumAsync(m => (decimal?)m.Subscription.Price) ?? 0;

                var totalPublishedBlogs = await UnitOfWork.GetRepository<Blog>()
                    .Entities
                    .Where(b => b.IsPublished && !b.DeletedTime.HasValue)
                    .CountAsync();

                var response = new DashboardStatisticResponse
                {
                    TotalNewUsersInMonth = totalNewUsers,
                    TotalActiveAdvertise = totalActiveAdvertise,
                    TotalRevenueInMonth = totalRevenueInMonth,
                    TotalPublishedBlogs = totalPublishedBlogs,
                };

                // Lấy doanh thu theo ngày trong tháng hiện tại
                var revenueData = await UnitOfWork.GetRepository<Membership>()
                    .Entities
                    .Where(m => m.CreatedTime >= startOfMonth && !m.DeletedTime.HasValue)
                    .GroupBy(m => m.CreatedTime.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Revenue = g.Sum(m => m.Subscription.Price)
                    })
                    .ToListAsync();

                // Tạo danh sách tất cả các ngày trong tháng hiện tại
                var daysInMonth = Enumerable.Range(0, DateTime.DaysInMonth(now.Year, now.Month))
                    .Select(i => startOfMonth.AddDays(i).Date)
                    .ToList();

                // Merge dữ liệu doanh thu (nếu ngày nào không có thì gán 0)
                response.RevenueInMonth = daysInMonth
                    .Select(day => new RevenueInDay
                    {
                        Date = day,
                        Revenue = revenueData.FirstOrDefault(r => r.Date == day)?.Revenue ?? 0
                    })
                    .ToList();


                response.RecentReports = await UnitOfWork.GetRepository<Report>()
                    .Entities
                    .Where(r => !r.DeletedTime.HasValue)
                    .OrderByDescending(r => r.CreatedTime)
                    .Take(5)
                    .Select(r => new RecentReports
                    {
                        Id = r.Id,
                        UserId = r.UserId,
                        AvatarUrl = r.User.AvatarUrl,
                        FullName = r.User.FullName,
                        Title = r.Title,
                        ReportType = r.ReportType.Name,
                        ReportDate = r.CreatedTime,
                        Status = r.Status
                    })
                    .ToListAsync();

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error occurred while handling DashboardStatisticQuery");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.INTERNAL_SERVER_ERROR);
            }
        }
    }
}
