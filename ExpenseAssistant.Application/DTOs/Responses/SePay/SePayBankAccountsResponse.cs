using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SePayBankAccountsResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public List<BankAccountDto> Data { get; set; } = new List<BankAccountDto>();

        [JsonPropertyName("meta")]
        public MetaDto Meta { get; set; } = new MetaDto();
    }
}
