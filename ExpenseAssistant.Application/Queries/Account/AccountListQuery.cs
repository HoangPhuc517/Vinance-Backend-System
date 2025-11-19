using ExpenseAssistant.Application.DTOs.Requests.Account;

namespace ExpenseAssistant.Application.Queries.Account
{
    public class AccountListQuery : IRequest<BasePaginatedList<GetListAccountResponse>>
    {
        public AccountRequest AccountRequest { get; set; }
        public AccountListQuery(AccountRequest accountRequest)
        {
            AccountRequest = accountRequest;
        }
    }
}
