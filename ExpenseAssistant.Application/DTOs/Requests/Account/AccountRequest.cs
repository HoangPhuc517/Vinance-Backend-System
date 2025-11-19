namespace ExpenseAssistant.Application.DTOs.Requests.Account
{
    public class AccountRequest : BaseGetListRequest
    {
        public string? Keyword { get; set; }
        public bool? IsActive { get; set; }
        public AccountSortBy SortBy{ get; set; } = AccountSortBy.CreatedTime;
        public bool? EmailConfirmed { get; set; }
        public bool? TwoFactorEnabled { get; set; }
        public bool IsDescending { get; set; } = true;
    }
}
