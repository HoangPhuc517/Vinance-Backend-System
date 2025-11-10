namespace ExpenseAssistant.Application.DTOs.Requests.Advertise
{
    public class FilterAdvertiseRequest : BaseGetListRequest
    {
        public string? Search { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public AdvertiseStatus? Status { get; set; } = null;
        public AdvertiseSortBy SortBy { get; set; } = AdvertiseSortBy.CreatedTime;
        public bool IsDescending { get; set; } = true;
    }
}
