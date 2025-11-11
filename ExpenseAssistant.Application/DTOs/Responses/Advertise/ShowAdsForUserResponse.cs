namespace ExpenseAssistant.Application.DTOs.Responses.Advertise
{
    public class ShowAdsForUserResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string RedirectUrl { get; set; } = null!;
    }
}
