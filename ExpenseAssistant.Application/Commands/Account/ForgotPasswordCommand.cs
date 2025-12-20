using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
	public class ForgotPasswordCommand : IRequest<string>
	{
		public ForgotPasswordRequest ForgotPasswordRequest { get; set; }

		public ForgotPasswordCommand(ForgotPasswordRequest forgotPasswordRequest)
		{
			ForgotPasswordRequest = forgotPasswordRequest;
		}
	}
}

