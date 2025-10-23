using ExpenseAssistant.Application.DTOs.Responses.Auth;
using ExpenseAssistant.Domain.Enums;
using Microsoft.AspNetCore.Authentication;

namespace ExpenseAssistant.Application.Commands.Account
{
	public class OAuthLoginCommand : IRequest<AuthenResponse>
	{
		public AuthenticateResult AuthenticateResult { get; set; }
		public OAuthProvider Provider { get; set; }

		public OAuthLoginCommand(AuthenticateResult authenticateResult, OAuthProvider provider)
		{
			AuthenticateResult = authenticateResult;
			Provider = provider;
		}
	}
}
