using ExpenseAssistant.Application.DTOs.Requests.Account;

namespace ExpenseAssistant.Application.Commands.Account
{
    public class UpdateAccountCommand : IRequest
    {
        public UpdateAccountRequest UpdateAccountRequest { get; set; }
        public UpdateAccountCommand(UpdateAccountRequest updateAccountRequest)
        {
            UpdateAccountRequest = updateAccountRequest;
        }
    }
}
