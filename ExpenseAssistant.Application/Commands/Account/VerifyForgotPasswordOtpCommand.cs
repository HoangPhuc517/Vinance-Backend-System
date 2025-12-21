using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
	public class VerifyForgotPasswordOtpCommand : IRequest<VerifyOtpResponse>
	{
		public VerifyForgotPasswordOtpRequest Request { get; set; }

		public VerifyForgotPasswordOtpCommand(VerifyForgotPasswordOtpRequest request)
		{
			Request = request;
		}
	}
}

