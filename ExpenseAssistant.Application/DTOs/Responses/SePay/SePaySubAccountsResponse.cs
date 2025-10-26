using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SePaySubAccountsResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public List<SubAccountDto> Data { get; set; } = new List<SubAccountDto>();

        [JsonPropertyName("meta")]
        public MetaDto Meta { get; set; } = new MetaDto();
    }
}
