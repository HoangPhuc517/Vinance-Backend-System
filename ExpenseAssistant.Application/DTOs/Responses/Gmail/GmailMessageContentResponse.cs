namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailMessageContentResponse
	{
		public string Subject { get; set; } = string.Empty;
		public string From { get; set; } = string.Empty;
		public string Html { get; set; } = string.Empty;
	}
}

