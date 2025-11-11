namespace ExpenseAssistant.Application.DTOs.Responses.AdminStatistic
{
    public class DashboardStatisticResponse
    {
        public int TotalNewUsersInMonth { get; set; } = 0;
        public int TotalActiveAdvertise { get; set; } = 0;
        public decimal TotalRevenueInMonth { get; set; } = 0;
        public int TotalPublishedBlogs { get; set; } = 0;
        public List<RevenueInDay> RevenueInMonth { get; set; } = new();
        public List<RecentReports> RecentReports { get; set; } = new();
    }

    public class RevenueInDay
    {
        public DateTimeOffset Date { get; set; }
        public decimal Revenue { get; set; } = 0;
    }

    public class RecentReports
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? AvatarUrl { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ReportType { get; set; } = string.Empty;
        public DateTimeOffset ReportDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
