namespace ExpenseAssistant.Application.DTOs.Responses.Account
{
    public class GetListAccountResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public DateTimeOffset DOB { get; set; }
        public string Gender { get; set; } = null!;
        public bool EmailConfirmed { get; set; } 
        public bool TwoFactorEnabled { get; set; }
        public bool IsActive { get; set; }
    }
}
