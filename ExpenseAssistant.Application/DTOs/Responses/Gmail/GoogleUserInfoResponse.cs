using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GoogleUserInfoResponse
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = string.Empty;

		[JsonPropertyName("email")]
		public string Email { get; set; } = string.Empty;

		[JsonPropertyName("verified_email")]
		public bool VerifiedEmail { get; set; }

		[JsonPropertyName("name")]
		public string? Name { get; set; }

		[JsonPropertyName("given_name")]
		public string? GivenName { get; set; }

		[JsonPropertyName("family_name")]
		public string? FamilyName { get; set; }

		[JsonPropertyName("picture")]
		public string? Picture { get; set; }

		[JsonPropertyName("locale")]
		public string? Locale { get; set; }
	}
}

