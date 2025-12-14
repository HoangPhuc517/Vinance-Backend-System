using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailMessageDetailResponse
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = string.Empty;
		[JsonPropertyName("snippet")]
		public string Snippet { get; set; } = string.Empty;

		[JsonPropertyName("payload")]
		public GmailMessagePayload? Payload { get; set; }

		[JsonPropertyName("internalDate")]
		public string? InternalDate { get; set; }
	}

	public class GmailMessagePayload
	{
		[JsonPropertyName("headers")]
		public List<GmailHeader> Headers { get; set; } = new();

		[JsonPropertyName("body")]
		public GmailMessageBody? Body { get; set; }

		[JsonPropertyName("parts")]
		public List<GmailMessagePart>? Parts { get; set; }
	}

	public class GmailHeader
	{
		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;

		[JsonPropertyName("value")]
		public string Value { get; set; } = string.Empty;
	}

	public class GmailMessagePart
	{
		[JsonPropertyName("partId")]
		public string? PartId { get; set; }

		[JsonPropertyName("mimeType")]
		public string MimeType { get; set; } = string.Empty;

		[JsonPropertyName("filename")]
		public string? Filename { get; set; }

		[JsonPropertyName("headers")]
		public List<GmailHeader> Headers { get; set; } = new();

		[JsonPropertyName("body")]
		public GmailMessageBody? Body { get; set; }

		[JsonPropertyName("parts")]
		public List<GmailMessagePart>? Parts { get; set; }
	}

	public class GmailMessageBody
	{
		[JsonPropertyName("data")]
		public string? Data { get; set; }

		[JsonPropertyName("attachmentId")]
		public string? AttachmentId { get; set; }
	}
}

