namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class RevenueStatisticResponse
    {
        public RevenueCardStats CardStats { get; set; } = new();
        public RevenueChartData RevenueChart { get; set; } = new();
        public PackageChartData PackageChart { get; set; } = new();
    }

    public class RevenueCardStats
    {
        /// <summary>
        /// Tổng doanh thu
        /// </summary>
        public decimal TotalRevenue { get; set; }
        public string TotalRevenueChange { get; set; } = string.Empty;
        public decimal TotalRevenueChangePercent { get; set; }

        /// <summary>
        /// Số giao dịch thành công
        /// </summary>
        public int SuccessfulTransactions { get; set; }
        public string SuccessfulTransactionsChange { get; set; } = string.Empty;
        public decimal SuccessfulTransactionsChangePercent { get; set; }
    }

    public class RevenueChartData
    {
        public decimal MaxRevenue { get; set; }
        public List<DailyRevenue> DailyRevenues { get; set; } = new();
    }

    public class DailyRevenue
    {
        public DateTimeOffset Date { get; set; } 
        public decimal Revenue { get; set; }
    }

    public class PackageChartData
    {
        public List<PackageRevenue> PackageRevenues { get; set; } = new();
    }

    public class PackageRevenue
    {
        public Guid SubscriptionId { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public decimal Percentage { get; set; }
    }
}
