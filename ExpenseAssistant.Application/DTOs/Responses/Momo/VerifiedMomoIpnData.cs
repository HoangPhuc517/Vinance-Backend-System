namespace ExpenseAssistant.Application.DTOs.Responses.Momo
{
	public class VerifiedMomoIpnData
	{
		public string OrderId { get; set; } = string.Empty;
		public long Amount { get; set; }
		public int ResultCode { get; set; }
		public string Message { get; set; } = string.Empty;
		public long? TransId { get; set; }
	}
}

