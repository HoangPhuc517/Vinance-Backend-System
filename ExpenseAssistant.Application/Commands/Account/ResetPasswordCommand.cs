using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
	public class ResetPasswordCommand : IRequest<string>
	{
		public ResetPasswordRequest ResetPasswordRequest { get; set; }

		public ResetPasswordCommand(ResetPasswordRequest resetPasswordRequest)
		{
			ResetPasswordRequest = resetPasswordRequest;
		}
	}
}

