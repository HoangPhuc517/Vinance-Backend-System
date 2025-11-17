namespace ExpenseAssistant.Application.DTOs.Requests.Subscription
{
    public class GetSubscriptionListRequest
    {
        public string? Keyword { get; set; }
        public bool? IsActive { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

