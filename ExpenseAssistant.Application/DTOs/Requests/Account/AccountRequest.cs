namespace ExpenseAssistant.Application.DTOs.Requests.Account
{
    public class AccountRequest : BaseGetListRequest
    {
        public string? Keyword { get; set; }
        public Guid? UserId { get; set; }
        public AccountStatus? Status { get; set; }
        public bool? OrderByNameDes { get; set; } = false;
    }
}
