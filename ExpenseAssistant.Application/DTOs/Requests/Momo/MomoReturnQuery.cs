namespace ExpenseAssistant.Application.DTOs.Requests.Momo
{
	public class MomoReturnQuery
	{
		public string? OrderId { get; set; }
		public string? RequestId { get; set; }
		public int? ResultCode { get; set; }
		public string? Message { get; set; }
		public long? TransId { get; set; }
	}
}
