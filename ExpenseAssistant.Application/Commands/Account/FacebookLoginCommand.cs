using ExpenseAssistant.Application.DTOs.Responses.Auth;
using Microsoft.AspNetCore.Authentication;

namespace ExpenseAssistant.Application.Commands.Account
{
    public class FacebookLoginCommand : IRequest<AuthenResponse>
	{
		public AuthenticateResult authenticateResult { get; set; }

		public FacebookLoginCommand(AuthenticateResult authenticateResult)
		{
			this.authenticateResult = authenticateResult;
		}
	}
}
