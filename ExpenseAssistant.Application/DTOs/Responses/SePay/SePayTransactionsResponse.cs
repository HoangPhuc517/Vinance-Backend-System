using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SePayTransactionsResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public List<TransactionDto> Data { get; set; } = new List<TransactionDto>();

        [JsonPropertyName("meta")]
        public MetaDto Meta { get; set; } = new MetaDto();
    }
}
