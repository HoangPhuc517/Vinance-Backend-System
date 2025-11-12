namespace ExpenseAssistant.Application.DTOs.Responses.AdminStatistic
{
    public class AdvertiseStatisticResponse
    {
        public int TotalAdvertises { get; set; } = 0;
        public int NotStartedAdvertises { get; set; } = 0;
        public int ActiveAdvertises { get; set; } = 0;
        public int CompletedAdvertises { get; set; } = 0;
    }
}
