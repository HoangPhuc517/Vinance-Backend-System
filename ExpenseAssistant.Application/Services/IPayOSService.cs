using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;

namespace ExpenseAssistant.Application.Services
{
	public interface IPayOSService
	{
		Task<CreatePaymentLinkResponse> CreatePaymentLink(string subname, int quantity, int price, string description);
		Task<VerifiedWebhookData> VerifyWebhook(PayOSWebhookRequest webhookData);
		Task<string> ConfirmWebhook(string webhookURL);
	}
}
