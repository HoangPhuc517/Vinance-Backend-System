namespace ExpenseAssistant.Application.DTOs.Responses.PayOS
{
	public class CreatePaymentLinkResponse
	{
		public string PaymentLink { get; set; } = string.Empty;
		public long OrderCode { get; set; }
	}
}

