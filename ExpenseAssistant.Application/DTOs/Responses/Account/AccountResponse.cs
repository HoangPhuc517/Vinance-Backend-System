namespace ExpenseAssistant.Application.DTOs.Responses.Account
{
    public class AccountResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public DateTimeOffset DOB { get; set; }
        public string Gender { get; set; }
        public decimal Salary { get; set; }
        public string Location { get; set; }
        public string Job { get; set; }
        public bool IsActive { get; set; }
        public bool TwoFactorEnabled { get; set; }
    }
}
