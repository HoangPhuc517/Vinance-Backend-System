using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class BankDto
    {
        [JsonPropertyName("short_name")]
        public string ShortName { get; set; } = string.Empty;

        [JsonPropertyName("full_name")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("bin")]
        public string Bin { get; set; } = string.Empty;

        [JsonPropertyName("icon_url")]
        public string IconUrl { get; set; } = string.Empty;

        [JsonPropertyName("logo_url")]
        public string LogoUrl { get; set; } = string.Empty;
    }
}
