using ExpenseAssistant.Domain.Entities;

namespace ExpenseAssistant.Application.DTOs.Responses.PayOS
{
	public class HandleWebhookResponse
	{
		public Membership? Membership { get; set; }
		public bool IsTestWebhook { get; set; }
		public string Message { get; set; } = string.Empty;
	}
}

