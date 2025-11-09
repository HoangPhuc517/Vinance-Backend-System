namespace ExpenseAssistant.Application.DTOs.Responses.PayOS
{
	public class VerifiedWebhookData
	{
		public long OrderCode { get; set; }
		public long Amount { get; set; }
		public string Code { get; set; } = string.Empty;
		public string Desc { get; set; } = string.Empty;
		public string? TransactionDateTime { get; set; }
	}
}

