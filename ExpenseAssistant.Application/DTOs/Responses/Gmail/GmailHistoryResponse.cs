using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailHistoryResponse
	{
		[JsonPropertyName("historyId")]
		public string HistoryId { get; set; } = string.Empty;

		[JsonPropertyName("history")]
		public List<GmailHistoryItem> History { get; set; } = new();

		[JsonPropertyName("nextPageToken")]
		public string? NextPageToken { get; set; }
	}

	public class GmailHistoryResult
	{
		public List<string> MessageIds { get; set; } = new();
		public string LatestHistoryId { get; set; } = string.Empty;
	}

	public class GmailHistoryItem
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = string.Empty;

		[JsonPropertyName("messages")]
		public List<GmailMessageReference>? Messages { get; set; }

		[JsonPropertyName("messagesAdded")]
		public List<GmailHistoryMessageAdded>? MessagesAdded { get; set; }

		[JsonPropertyName("messagesDeleted")]
		public List<GmailHistoryMessageDeleted>? MessagesDeleted { get; set; }

		[JsonPropertyName("labelsAdded")]
		public List<GmailHistoryLabelChange>? LabelsAdded { get; set; }

		[JsonPropertyName("labelsRemoved")]
		public List<GmailHistoryLabelChange>? LabelsRemoved { get; set; }
	}

	public class GmailHistoryMessageAdded
	{
		[JsonPropertyName("message")]
		public GmailMessageReference? Message { get; set; }
	}

	public class GmailHistoryMessageDeleted
	{
		[JsonPropertyName("message")]
		public GmailMessageReference? Message { get; set; }
	}

	public class GmailHistoryLabelChange
	{
		[JsonPropertyName("message")]
		public GmailMessageReference? Message { get; set; }

		[JsonPropertyName("labelIds")]
		public List<string>? LabelIds { get; set; }
	}
}

