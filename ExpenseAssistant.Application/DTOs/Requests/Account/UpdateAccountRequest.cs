namespace ExpenseAssistant.Application.DTOs.Requests.Account
{
    public class UpdateAccountRequest
    {
        public string FullName { get; set; } = string.Empty;
        public DateTimeOffset DOB { get; set; } = default;
        public string Gender { get; set; } = string.Empty;
        public decimal Salary { get; set; } = default;
        public string Location { get; set; } = string.Empty;
        public string Job { get; set; } = string.Empty;
    }
}
