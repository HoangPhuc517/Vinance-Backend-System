using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SePayWebhooksResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public List<WebhookDto> Data { get; set; } = new List<WebhookDto>();

        [JsonPropertyName("meta")]
        public MetaDto Meta { get; set; } = new MetaDto();
    }
}
