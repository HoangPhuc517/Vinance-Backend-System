
using ExpenseAssistant.Application.DTOs.Requests.Auth;

namespace ExpenseAssistant.Application.Commands.Account
{
    public class ConfirmEmailCommand : IRequest<string>
	{
		public ConfirmEmailRequest ConfirmEmailRequest { get; set; }
		public ConfirmEmailCommand(ConfirmEmailRequest confirmEmailRequest)
		{
			ConfirmEmailRequest = confirmEmailRequest;
		}
	}
}
