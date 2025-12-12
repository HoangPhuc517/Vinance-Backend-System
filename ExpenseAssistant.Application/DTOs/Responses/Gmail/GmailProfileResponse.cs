using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailProfileResponse
	{
		[JsonPropertyName("emailAddress")]
		public string EmailAddress { get; set; } = string.Empty;

		[JsonPropertyName("messagesTotal")]
		public int MessagesTotal { get; set; }

		[JsonPropertyName("threadsTotal")]
		public int ThreadsTotal { get; set; }

		[JsonPropertyName("historyId")]
		public string? HistoryId { get; set; }
	}
}

