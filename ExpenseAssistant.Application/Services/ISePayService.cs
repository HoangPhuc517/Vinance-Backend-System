using ExpenseAssistant.Application.DTOs.Requests.SePay;
using ExpenseAssistant.Application.DTOs.Responses.SePay;

namespace ExpenseAssistant.Application.Services
{
	public interface ISePayService
	{
		string GetAuthorizationUrl();
		Task<SePayTokenResponse> ExchangeCodeForTokenAsync(SePayTokenRequest request);
		Task<SePayTokenResponse> RefreshTokenAsync(string refreshToken);
        
        Task<SePayBankAccountsResponse> GetBankAccountsAsync(string accessToken, int page = 1, int limit = 20);
        Task<SePayBankAccountDetailResponse> GetBankAccountDetailsAsync(string accessToken, int bankAccountId);
        Task<SePaySubAccountsResponse> GetSubAccountsAsync(string accessToken, int bankAccountId, int page = 1, int limit = 20);
        Task<SePayTransactionsResponse> GetTransactionsAsync(string accessToken, int? bankAccountId = null, string? accountNumber = null, string? referenceNumber = null, string? fromDate = null, string? toDate = null, decimal? amountOut = null, decimal? amountIn = null, int page = 1, int limit = 20);
        Task<dynamic> GetUserInfoAsync(string accessToken);
        
        Task<SePayWebhooksResponse> GetWebhooksAsync(string accessToken, string? webhookUrl = null, string? apiKey = null, int? active = null, int page = 1, int limit = 20);
        Task<SePayWebhookDetailResponse> GetWebhookDetailsAsync(string accessToken, int webhookId);
        Task<SePayWebhookCreateResponse> CreateWebhookAsync(string accessToken, SePayWebhookCreateRequest request);
        Task<SePayWebhookUpdateResponse> UpdateWebhookAsync(string accessToken, int webhookId, SePayWebhookUpdateRequest request);
        Task<SePayWebhookDeleteResponse> DeleteWebhookAsync(string accessToken, int webhookId);
	}
}
