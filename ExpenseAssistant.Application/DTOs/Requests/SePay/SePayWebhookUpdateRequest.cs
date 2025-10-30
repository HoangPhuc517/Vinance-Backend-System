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

        [JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        [JsonPropertyName("is_verify_payment")]
        public bool? IsVerifyPayment { get; set; }

        [JsonPropertyName("skip_if_no_code")]
        public bool? SkipIfNoCode { get; set; }

        [JsonPropertyName("retry_conditions")]
        public RetryConditionsRequestDto? RetryConditions { get; set; }

        [JsonPropertyName("only_va")]
        public bool? OnlyVa { get; set; }

        [JsonPropertyName("active")]
        public bool? Active { get; set; }

        [JsonPropertyName("api_key")]
        public string? ApiKey { get; set; }

        [JsonPropertyName("request_content_type")]
        public string? RequestContentType { get; set; }

        [JsonPropertyName("bank_sub_account_ids")]
        public List<int>? BankSubAccountIds { get; set; }

        [JsonPropertyName("oauth2_client_id")]
        public string? Oauth2ClientId { get; set; }

        [JsonPropertyName("oauth2_client_secret")]
        public string? Oauth2ClientSecret { get; set; }

        [JsonPropertyName("oauth2_access_token_url")]
        public string? Oauth2AccessTokenUrl { get; set; }
    }

    public class RetryConditionsRequestDto
    {
        [JsonPropertyName("non_2xx_status_code")]
        public int? Non2xxStatusCode { get; set; }
    }
}
