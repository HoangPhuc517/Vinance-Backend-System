using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
	public class LoginCommand : IRequest<AuthenResponse>
    {
		public LoginRequest LoginRequest { get; set; }
		public LoginCommand(LoginRequest loginRequest)
		{
			LoginRequest = loginRequest;
		}
	}
}
