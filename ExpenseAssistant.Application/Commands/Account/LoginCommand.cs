using MediatR;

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
