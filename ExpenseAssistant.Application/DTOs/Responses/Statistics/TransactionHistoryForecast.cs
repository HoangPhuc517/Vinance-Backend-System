namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class TransactionHistoryForecast
    {
        public DateTimeOffset Date { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class CategoryForecast
    {
        public Guid CategoryId { get; set; }
        public List<TransactionHistoryForecast> TransactionHistories { get; set; } = new();
    }

    public class UserForecastCache
    {
        public Guid UserId { get; set; }
        public List<CategoryForecast> CategoryForecasts { get; set; } = new();
    }

    public class ForecastCacheSaved
    {
        public Guid UserId { get; set; }
        public List<ForecastResponse> ForecastResponses { get; set; } = new();
    }

    public class ForecastResponse
    {
        public Guid CategoryId { get; set; }
        public decimal ForecastAmount { get; set; }
    }
}
