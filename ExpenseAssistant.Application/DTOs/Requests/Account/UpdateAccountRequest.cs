namespace ExpenseAssistant.Application.DTOs.Requests.Account
{
    public class UpdateAccountRequest
    {
        public string FullName { get; set; } = null!;
        public DateTimeOffset DOB { get; set; }
        public string Gender { get; set; }
        public decimal Salary { get; set; }
        public string Location { get; set; }
        public string Job { get; set; }
    }
}
