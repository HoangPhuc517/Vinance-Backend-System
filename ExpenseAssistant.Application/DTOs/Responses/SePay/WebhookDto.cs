using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class WebhookDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("bank_account_id")]
        public int BankAccountId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("event_type")]
        public string EventType { get; set; } = string.Empty;

        [JsonPropertyName("authen_type")]
        public string AuthenType { get; set; } = string.Empty;

        [JsonPropertyName("webhook_url")]
        public string WebhookUrl { get; set; } = string.Empty;

        [JsonPropertyName("is_verify_payment")]
        public bool IsVerifyPayment { get; set; }

        [JsonPropertyName("skip_if_no_code")]
        public bool SkipIfNoCode { get; set; }

        [JsonPropertyName("retry_conditions")]
        public RetryConditionsDto RetryConditions { get; set; } = new RetryConditionsDto();

        [JsonPropertyName("only_va")]
        public bool OnlyVa { get; set; }

        [JsonPropertyName("active")]
        public bool Active { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; } = string.Empty;

        [JsonPropertyName("api_key")]
        public string? ApiKey { get; set; }

        [JsonPropertyName("request_content_type")]
        public string? RequestContentType { get; set; }

        [JsonPropertyName("bank_sub_account_ids")]
        public List<int> BankSubAccountIds { get; set; } = new List<int>();

        [JsonPropertyName("oauth2_client_id")]
        public string? Oauth2ClientId { get; set; }

        [JsonPropertyName("oauth2_client_secret")]
        public string? Oauth2ClientSecret { get; set; }

        [JsonPropertyName("oauth2_access_token_url")]
        public string? Oauth2AccessTokenUrl { get; set; }
    }

    public class RetryConditionsDto
    {
        [JsonPropertyName("non_2xx_status_code")]
        public int Non2xxStatusCode { get; set; }
    }
}
