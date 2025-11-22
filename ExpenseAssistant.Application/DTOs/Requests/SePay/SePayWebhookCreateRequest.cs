using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Requests.SePay
{
    public class SePayWebhookCreateRequest
    {
        [JsonPropertyName("bank_account_id")]
        public int BankAccountId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("event_type")]
        public string EventType { get; set; } = string.Empty;

        [JsonPropertyName("authen_type")]
        public string AuthenType { get; set; } = string.Empty;

        [JsonPropertyName("request_content_type")]
        public string RequestContentType { get; set; } = string.Empty;

        [JsonPropertyName("webhook_url")]
        public string WebhookUrl { get; set; } = string.Empty;

        [JsonPropertyName("is_verify_payment")]
        public int IsVerifyPayment { get; set; } // 0: no, 1: yes
    }
}
