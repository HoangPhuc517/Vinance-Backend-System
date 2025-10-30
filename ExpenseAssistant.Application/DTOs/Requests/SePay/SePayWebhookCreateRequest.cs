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

        [JsonPropertyName("webhook_url")]
        public string WebhookUrl { get; set; } = string.Empty;

        [JsonPropertyName("is_verify_payment")]
        public int IsVerifyPayment { get; set; } // 0: no, 1: yes

        [JsonPropertyName("skip_if_no_code")]
        public int? SkipIfNoCode { get; set; } // 0: no, 1: yes

        [JsonPropertyName("active")]
        public int? Active { get; set; } // 0: inactive, 1: active

        [JsonPropertyName("retry_conditions")]
        public RetryConditionsCreateDto? RetryConditions { get; set; }

        [JsonPropertyName("only_va")]
        public int? OnlyVa { get; set; } // 0: no, 1: yes

        [JsonPropertyName("bank_sub_account_ids")]
        public List<int>? BankSubAccountIds { get; set; } // Required if only_va=1

        // OAuth2.0 parameters
        [JsonPropertyName("oauth2_access_token_url")]
        public string? Oauth2AccessTokenUrl { get; set; }

        [JsonPropertyName("oauth2_client_id")]
        public string? Oauth2ClientId { get; set; }

        [JsonPropertyName("oauth2_client_secret")]
        public string? Oauth2ClientSecret { get; set; }

        // Api_Key parameters
        [JsonPropertyName("api_key")]
        public string? ApiKey { get; set; }

        [JsonPropertyName("request_content_type")]
        public string? RequestContentType { get; set; }
    }

    public class RetryConditionsCreateDto
    {
        [JsonPropertyName("non_2xx_status_code")]
        public int? Non2xxStatusCode { get; set; }
    }
}
