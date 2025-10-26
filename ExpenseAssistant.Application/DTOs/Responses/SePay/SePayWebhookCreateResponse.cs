using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SePayWebhookCreateResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
