namespace ExpenseAssistant.Application.DTOs.Responses.Momo
{
	public class CreateMomoPaymentLinkResponse
	{
		public string PaymentUrl { get; set; } = string.Empty;
		public string OrderId { get; set; } = string.Empty;
		public string RequestId { get; set; } = string.Empty;
	}
}

