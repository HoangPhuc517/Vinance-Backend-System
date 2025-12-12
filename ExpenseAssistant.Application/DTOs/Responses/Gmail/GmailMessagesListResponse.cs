using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailMessagesListResponse
	{
		[JsonPropertyName("messages")]
		public List<GmailMessageReference> Messages { get; set; } = new();

		[JsonPropertyName("nextPageToken")]
		public string? NextPageToken { get; set; }

		[JsonPropertyName("resultSizeEstimate")]
		public int ResultSizeEstimate { get; set; }
	}

	public class GmailMessageReference
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = string.Empty;

		[JsonPropertyName("threadId")]
		public string ThreadId { get; set; } = string.Empty;
	}
}

