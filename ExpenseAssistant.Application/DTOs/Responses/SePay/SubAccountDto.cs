using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class SubAccountDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("bank_account_id")]
        public int BankAccountId { get; set; }

        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; } = string.Empty;

        [JsonPropertyName("account_holder_name")]
        public string AccountHolderName { get; set; } = string.Empty;

        [JsonPropertyName("label")]
        public string? Label { get; set; }

        [JsonPropertyName("acc_type")]
        public string AccType { get; set; } = string.Empty;

        [JsonPropertyName("active")]
        public bool Active { get; set; }

        [JsonPropertyName("va_active")]
        public bool VaActive { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; } = string.Empty; // Hoặc DateTime nếu bạn muốn parse

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; } = string.Empty; // Hoặc DateTime nếu bạn muốn parse
    }
}
