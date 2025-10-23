
using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
    public class RegisterCommand : IRequest<string>
	{
		public RegisterRequest RegisterRequest { get; set; }

		public RegisterCommand(RegisterRequest registerRequest)
		{
			RegisterRequest = registerRequest;
		}
	}

}
