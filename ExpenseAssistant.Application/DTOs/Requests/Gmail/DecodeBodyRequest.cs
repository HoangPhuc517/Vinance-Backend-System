namespace ExpenseAssistant.Application.DTOs.Requests.Gmail
{
	public class DecodeBodyRequest
	{
		public Guid GmailId { get; set; }
		public string MessageId { get; set; } = string.Empty;
	}
}

