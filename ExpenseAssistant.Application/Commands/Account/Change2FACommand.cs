
using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
    public class Change2FACommand : IRequest<string>
	{
		public ChangeTwoFactorRequest Change2FARequest { get; set; }
		public Change2FACommand(ChangeTwoFactorRequest change2FARequest)
		{
			Change2FARequest = change2FARequest;
		}
	}
}
