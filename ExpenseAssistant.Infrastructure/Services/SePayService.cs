
namespace ExpenseAssistant.Infrastructure.Services
{
	public class SePayService : ISePayService
	{
		private readonly SePayOptions _sePayOptions;
		private readonly HttpClient _httpClient;
		private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

		public SePayService(IOptions<SePayOptions> sePayOptions, HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
		{
			_sePayOptions = sePayOptions.Value;
			_httpClient = httpClient;
			_httpContextAccessor = httpContextAccessor;
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };
		}

		public string GetAuthorizationUrl()
		{
			var bytes = new byte[32];
			using (var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(bytes);
			}
			var state = Convert.ToBase64String(bytes);

			var httpContext = _httpContextAccessor.HttpContext;
			if (httpContext != null)
			{
				httpContext.Session.SetString("SePay_State", state);
			}

			var queryParams = new Dictionary<string, string>
			{
				["response_type"] = "code",
				["client_id"] = _sePayOptions.ClientId,
				["redirect_uri"] = _sePayOptions.RedirectUri,
				["scope"] = string.Join(" ", _sePayOptions.Scopes),
				["state"] = state
			};

			var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={kvp.Value}"));
			var authorizationUrl = $"{_sePayOptions.OauthUrl}/authorize?{queryString}";

			return authorizationUrl;
		}

		public async Task<SePayTokenResponse> ExchangeCodeForTokenAsync(SePayTokenRequest request)
		{
			var httpContext = _httpContextAccessor.HttpContext;
			if (httpContext != null)
			{
				var storedState = httpContext.Session.GetString("SePay_State");
				
				// Nếu có state trong session, validate nó
				// Nếu không có state trong session nhưng có state trong request, cho phép (flow thủ công)
				if (!string.IsNullOrEmpty(storedState))
				{
					if (storedState != request.State)
					{
						throw new InvalidOperationException("Invalid state parameter. Possible CSRF attack detected.");
					}
					httpContext.Session.Remove("SePay_State");
				}
				// Nếu không có state trong session và không có state trong request, vẫn cho phép
				// (đây là flow thủ công khi user nhập code/state từ URL callback)
			}

			var tokenEndpoint = $"{_sePayOptions.OauthUrl}/token";

			var formData = new List<KeyValuePair<string, string>>
			{
				new("grant_type", "authorization_code"),
				new("code", request.Code),
				new("redirect_uri", _sePayOptions.RedirectUri),
				new("client_id", _sePayOptions.ClientId),
				new("client_secret", _sePayOptions.ClientSecret)
			};

			var formContent = new FormUrlEncodedContent(formData);

			try
			{
				var response = await _httpClient.PostAsync(tokenEndpoint, formContent);
				response.EnsureSuccessStatusCode();

				var jsonResponse = await response.Content.ReadAsStringAsync();
				var tokenResponse = JsonSerializer.Deserialize<SePayTokenResponse>(jsonResponse, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true,
					PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
				});

				return tokenResponse;
			}
			catch (HttpRequestException ex)
			{
				throw new InvalidOperationException($"Failed to exchange code for token: {ex.Message}", ex);
			}
		}

		public async Task<SePayTokenResponse> RefreshTokenAsync(string refreshToken)
		{
			var tokenEndpoint = $"{_sePayOptions.OauthUrl}/token";

			var formData = new List<KeyValuePair<string, string>>
			{
				new("grant_type", "refresh_token"),
				new("refresh_token", refreshToken),
				new("client_id", _sePayOptions.ClientId),
				new("client_secret", _sePayOptions.ClientSecret)
			};

			var formContent = new FormUrlEncodedContent(formData);

			try
			{
				var response = await _httpClient.PostAsync(tokenEndpoint, formContent);
				response.EnsureSuccessStatusCode();

				var jsonResponse = await response.Content.ReadAsStringAsync();
				var tokenResponse = JsonSerializer.Deserialize<SePayTokenResponse>(jsonResponse, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true,
					PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
				});
				return tokenResponse;
			}
			catch (HttpRequestException ex)
			{
				throw new InvalidOperationException($"Failed to refresh token: {ex.Message}", ex);
			}
		}

        private HttpRequestMessage CreateAuthenticatedRequest(HttpMethod method, string uri, string accessToken)
        {
            var request = new HttpRequestMessage(method, uri);
            request.Headers.Add("Authorization", $"Bearer {accessToken}");
            return request;
        }

        public async Task<SePayBankAccountsResponse> GetBankAccountsAsync(string accessToken, int page = 1, int limit = 20)
        {
            var uri = $"{_sePayOptions.BaseUrl}/bank-accounts?page={page}&limit={limit}";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var bankAccountsResponse = JsonSerializer.Deserialize<SePayBankAccountsResponse>(jsonResponse, _jsonSerializerOptions);
                return bankAccountsResponse ?? throw new Exception("Failed to deserialize bank accounts response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting bank accounts: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing bank accounts response: {ex.Message}", ex);
            }
        }

        public async Task<SePayBankAccountDetailResponse> GetBankAccountDetailsAsync(string accessToken, int bankAccountId)
        {
            var uri = $"{_sePayOptions.BaseUrl}/bank-accounts/{bankAccountId}";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var bankAccountDetailResponse = JsonSerializer.Deserialize<SePayBankAccountDetailResponse>(jsonResponse, _jsonSerializerOptions);
                return bankAccountDetailResponse ?? throw new Exception("Failed to deserialize bank account detail response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting bank account details: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing bank account detail response: {ex.Message}", ex);
            }
        }

        public async Task<SePaySubAccountsResponse> GetSubAccountsAsync(string accessToken, int bankAccountId, int page = 1, int limit = 20)
        {
            var uri = $"{_sePayOptions.BaseUrl}/bank-accounts/{bankAccountId}/sub-accounts?page={page}&limit={limit}";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var subAccountsResponse = JsonSerializer.Deserialize<SePaySubAccountsResponse>(jsonResponse, _jsonSerializerOptions);
                return subAccountsResponse ?? throw new Exception("Failed to deserialize sub-accounts response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting sub-accounts: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing sub-accounts response: {ex.Message}", ex);
            }
        }

        public async Task<SePayTransactionsResponse> GetTransactionsAsync(string accessToken, int? bankAccountId = null, string? accountNumber = null, string? referenceNumber = null, string? fromDate = null, string? toDate = null, decimal? amountOut = null, decimal? amountIn = null, int page = 1, int limit = 20)
        {
            var queryParams = new List<string>
            {
                $"page={page}",
                $"limit={limit}"
            };

            if (bankAccountId.HasValue)
                queryParams.Add($"bank_account_id={bankAccountId.Value}");
            
            if (!string.IsNullOrEmpty(accountNumber))
                queryParams.Add($"account_number={Uri.EscapeDataString(accountNumber)}");
            
            if (!string.IsNullOrEmpty(referenceNumber))
                queryParams.Add($"reference_number={Uri.EscapeDataString(referenceNumber)}");
            
            if (!string.IsNullOrEmpty(fromDate))
                queryParams.Add($"from_date={Uri.EscapeDataString(fromDate)}");
            
            if (!string.IsNullOrEmpty(toDate))
                queryParams.Add($"to_date={Uri.EscapeDataString(toDate)}");
            
            if (amountOut.HasValue)
                queryParams.Add($"amount_out={amountOut.Value}");
            
            if (amountIn.HasValue)
                queryParams.Add($"amount_in={amountIn.Value}");

            var queryString = string.Join("&", queryParams);
            var uri = $"{_sePayOptions.BaseUrl}/transactions?{queryString}";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var transactionsResponse = JsonSerializer.Deserialize<SePayTransactionsResponse>(jsonResponse, _jsonSerializerOptions);
                return transactionsResponse ?? throw new Exception("Failed to deserialize transactions response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting transactions: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing transactions response: {ex.Message}", ex);
            }
        }

        public async Task<dynamic> GetUserInfoAsync(string accessToken)
        {
            var uri = $"{_sePayOptions.BaseUrl}/me";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var userResponse = JsonSerializer.Deserialize<dynamic>(jsonResponse, _jsonSerializerOptions);
                return userResponse ?? throw new Exception("Failed to deserialize user response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting user info: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing user response: {ex.Message}", ex);
            }
        }

        // Webhook methods
        public async Task<SePayWebhooksResponse> GetWebhooksAsync(string accessToken, string? webhookUrl = null, string? apiKey = null, int? active = null, int page = 1, int limit = 20)
        {
            var queryParams = new List<string>
            {
                $"page={page}",
                $"limit={limit}"
            };

            if (!string.IsNullOrEmpty(webhookUrl))
                queryParams.Add($"webhook_url={Uri.EscapeDataString(webhookUrl)}");
            
            if (!string.IsNullOrEmpty(apiKey))
                queryParams.Add($"api_key={Uri.EscapeDataString(apiKey)}");
            
            if (active.HasValue)
                queryParams.Add($"active={active.Value}");

            var queryString = string.Join("&", queryParams);
            var uri = $"{_sePayOptions.BaseUrl}/webhooks?{queryString}";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var webhooksResponse = JsonSerializer.Deserialize<SePayWebhooksResponse>(jsonResponse, _jsonSerializerOptions);
                return webhooksResponse ?? throw new Exception("Failed to deserialize webhooks response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting webhooks: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing webhooks response: {ex.Message}", ex);
            }
        }

        public async Task<SePayWebhookDetailResponse> GetWebhookDetailsAsync(string accessToken, int webhookId)
        {
            var uri = $"{_sePayOptions.BaseUrl}/webhooks/{webhookId}";
            var request = CreateAuthenticatedRequest(HttpMethod.Get, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var webhookDetailResponse = JsonSerializer.Deserialize<SePayWebhookDetailResponse>(jsonResponse, _jsonSerializerOptions);
                return webhookDetailResponse ?? throw new Exception("Failed to deserialize webhook detail response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error getting webhook details: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing webhook detail response: {ex.Message}", ex);
            }
        }

        public async Task<SePayWebhookCreateResponse> CreateWebhookAsync(string accessToken, SePayWebhookCreateRequest request)
        {
            var uri = $"{_sePayOptions.BaseUrl}/webhooks";
            var httpRequest = CreateAuthenticatedRequest(HttpMethod.Post, uri, accessToken);

            var jsonContent = JsonSerializer.Serialize(request, _jsonSerializerOptions);
            httpRequest.Content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var createResponse = JsonSerializer.Deserialize<SePayWebhookCreateResponse>(jsonResponse, _jsonSerializerOptions);
                return createResponse ?? throw new Exception("Failed to deserialize webhook create response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error creating webhook: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing webhook create response: {ex.Message}", ex);
            }
        }

        public async Task<SePayWebhookUpdateResponse> UpdateWebhookAsync(string accessToken, int webhookId, SePayWebhookUpdateRequest request)
        {
            var uri = $"{_sePayOptions.BaseUrl}/webhooks/{webhookId}";
            var httpRequest = CreateAuthenticatedRequest(HttpMethod.Patch, uri, accessToken);

            var jsonContent = JsonSerializer.Serialize(request, _jsonSerializerOptions);
            httpRequest.Content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(httpRequest);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var updateResponse = JsonSerializer.Deserialize<SePayWebhookUpdateResponse>(jsonResponse, _jsonSerializerOptions);
                return updateResponse ?? throw new Exception("Failed to deserialize webhook update response.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error updating webhook: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing webhook update response: {ex.Message}", ex);
            }
        }

        public async Task<SePayWebhookDeleteResponse> DeleteWebhookAsync(string accessToken, int webhookId)
        {
            var uri = $"{_sePayOptions.BaseUrl}/webhooks/{webhookId}";
            var request = CreateAuthenticatedRequest(HttpMethod.Delete, uri, accessToken);

            try
            {
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(jsonResponse))
                {
                    return new SePayWebhookDeleteResponse
                    {
                        Message = "Webhook deleted successfully"
                    };
                }

                var deleteResponse = JsonSerializer.Deserialize<SePayWebhookDeleteResponse>(jsonResponse, _jsonSerializerOptions);
                return deleteResponse ?? new SePayWebhookDeleteResponse
                {
                    Message = "Webhook deleted successfully"
                };
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error deleting webhook: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Error deserializing webhook delete response: {ex.Message}", ex);
            }
        }
	}
}
