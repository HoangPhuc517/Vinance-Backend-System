using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class TransactionDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("bank_account_id")]
        public int BankAccountId { get; set; }

        [JsonPropertyName("bank_brand_name")]
        public string BankBrandName { get; set; } = string.Empty;

        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; } = string.Empty;

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; } = string.Empty;

        [JsonPropertyName("amount_out")]
        public decimal AmountOut { get; set; }

        [JsonPropertyName("amount_in")]
        public decimal AmountIn { get; set; }

        [JsonPropertyName("accumulated")]
        public decimal Accumulated { get; set; }

        [JsonPropertyName("transaction_content")]
        public string TransactionContent { get; set; } = string.Empty;

        [JsonPropertyName("reference_number")]
        public string ReferenceNumber { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("sub_account")]
        public string SubAccount { get; set; } = string.Empty;
    }
}
