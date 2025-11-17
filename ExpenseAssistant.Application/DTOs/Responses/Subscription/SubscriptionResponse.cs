namespace ExpenseAssistant.Application.DTOs.Responses.Subscription
{
    public class SubscriptionResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public string? Description { get; set; }
        public List<string> Features { get; set; } = new List<string>();
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
    }
}

