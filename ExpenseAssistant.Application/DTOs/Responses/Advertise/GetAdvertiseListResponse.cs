namespace ExpenseAssistant.Application.DTOs.Responses.Advertise
{
    public class GetAdvertiseListResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string RedirectUrl { get; set; } = null!;
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string Status { get; set; } = null!;
        public int ClickCount { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
    }
}
