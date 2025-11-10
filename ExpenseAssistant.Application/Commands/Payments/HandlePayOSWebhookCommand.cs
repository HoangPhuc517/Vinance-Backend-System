using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;

namespace ExpenseAssistant.Application.Commands.Payments
{
	public class HandlePayOSWebhookCommand : IRequest<HandleWebhookResponse>
	{
		public PayOSWebhookRequest WebhookRequest { get; set; }

		public HandlePayOSWebhookCommand(PayOSWebhookRequest webhookRequest)
		{
			WebhookRequest = webhookRequest;
		}
	}
}

