namespace ExpenseAssistant.Application.DTOs.Responses.AdminStatistic
{
    public class UserStatisticResponse
    {
        public int TotalUsers { get; set; } = 0;
        public int ActiveUsers { get; set; } = 0;
        public int Enabled2FAUsers { get; set; } = 0;
        public int InactiveUsers { get; set; } = 0;
    }
}
