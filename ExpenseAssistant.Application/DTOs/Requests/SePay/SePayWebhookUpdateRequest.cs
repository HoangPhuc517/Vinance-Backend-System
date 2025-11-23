using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Requests.SePay
{
    public class SePayWebhookUpdateRequest
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("event_type")]
        public string? EventType { get; set; }

        [JsonPropertyName("authen_type")]
        public string? AuthenType { get; set; }

        [JsonPropertyName("request_content_type")]
        public string? RequestContentType { get; set; }

        [JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        [JsonPropertyName("is_verify_payment")]
        public int? IsVerifyPayment { get; set; }
    }
}
