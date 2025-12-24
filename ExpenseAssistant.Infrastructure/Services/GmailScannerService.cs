using ExpenseAssistant.Application.DTOs.Responses.Gmail;
using System.Net.Http.Headers;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class GmailScannerService : IGmailScannerService
	{
		private readonly GmailOptions _gmailOptions;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly HttpClient _httpClient;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<GmailScannerService> _logger;

		public GmailScannerService(IOptions<GmailOptions> gmailOptions, IHttpContextAccessor httpContextAccessor,
			HttpClient httpClient, IUnitOfWork unitOfWork, ILogger<GmailScannerService> logger)
		{
			_gmailOptions = gmailOptions.Value;
			_httpContextAccessor = httpContextAccessor;
			_httpClient = httpClient;
			_unitOfWork = unitOfWork;
			_logger = logger;
		}

		public Task<string> LinkGmailAsync(Guid userId)
		{
			var bytes = new byte[32];
			using (var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(bytes);
			}
			var randomPart = Convert.ToBase64String(bytes);

			var userIdBytes = userId.ToByteArray();
			var combined = new byte[userIdBytes.Length + bytes.Length];
			Array.Copy(userIdBytes, 0, combined, 0, userIdBytes.Length);
			Array.Copy(bytes, 0, combined, userIdBytes.Length, bytes.Length);
			var state = Convert.ToBase64String(combined);

			var httpContext = _httpContextAccessor.HttpContext;
			if (httpContext != null)
			{
				httpContext.Session.SetString("Gmail_State", state);
			}

			var queryParams = new Dictionary<string, string>
			{
				["client_id"] = _gmailOptions.ClientId,
				["redirect_uri"] = _gmailOptions.RedirectUri,
				["response_type"] = "code",
				["scope"] = string.Join(" ", _gmailOptions.Scopes),
				["access_type"] = "offline",
				["prompt"] = "consent",
				["state"] = state
			};

			var queryString = string.Join("&", queryParams.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
			var authorizationUrl = $"{_gmailOptions.AuthUrl}?{queryString}";

			return Task.FromResult(authorizationUrl);
		}

		public Guid? DecodeUserIdFromState(string state)
		{
			try
			{
				var combined = Convert.FromBase64String(state);
				if (combined.Length < 16)
				{
					return null;
				}

				var userIdBytes = new byte[16];
				Array.Copy(combined, 0, userIdBytes, 0, 16);
				return new Guid(userIdBytes);
			}
			catch
			{
				return null;
			}
		}

		public async Task<GmailTokenResponse> ExchangeCodeForTokenAsync(string code, string state)
		{

			var tokenEndpoint = _gmailOptions.TokenUrl;

			var formData = new List<KeyValuePair<string, string>>
			{
				new("code", code),
				new("client_id", _gmailOptions.ClientId),
				new("client_secret", _gmailOptions.ClientSecret),
				new("redirect_uri", _gmailOptions.RedirectUri),
				new("grant_type", "authorization_code")
			};

			var formContent = new FormUrlEncodedContent(formData);

			var response = await _httpClient.PostAsync(tokenEndpoint, formContent);

			if (!response.IsSuccessStatusCode)
			{
				var errorContent = await response.Content.ReadAsStringAsync();
				throw new BaseException(StatusCodes.Status400BadRequest, errorContent);
			}

			var jsonResponse = await response.Content.ReadAsStringAsync();

			var tokenResponse = JsonSerializer.Deserialize<GmailTokenResponse>(jsonResponse, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			if (tokenResponse == null)
			{
				throw new BaseException(StatusCodes.Status500InternalServerError, "Không thể phân tích dữ liệu token từ Google. Vui lòng thử lại.");
			}

			return tokenResponse;
		}

		public async Task<GoogleUserInfoResponse> GetUserProfileAsync(string accessToken)
		{
			var request = new HttpRequestMessage(HttpMethod.Get, _gmailOptions.ProfileUrl);
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

			var response = await _httpClient.SendAsync(request);

			if (!response.IsSuccessStatusCode)
			{
				var errorContent = await response.Content.ReadAsStringAsync();
				throw new BaseException(StatusCodes.Status502BadGateway, $"Không thể lấy thông tin người dùng từ Google. Chi tiết: {errorContent}");
			}

			var jsonResponse = await response.Content.ReadAsStringAsync();

			var userInfo = JsonSerializer.Deserialize<GoogleUserInfoResponse>(jsonResponse, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			if (userInfo == null || string.IsNullOrEmpty(userInfo.Email))
			{
				throw new BaseException(StatusCodes.Status502BadGateway, "Không thể lấy thông tin người dùng từ Google. Vui lòng thử lại.");
			}

			return userInfo;
		}

		public async Task<string> RefreshAccessTokenAsync(Guid gmailId)
		{
			var gmail = await _unitOfWork.GetRepository<Gmail>()
				.Entities.FirstOrDefaultAsync(g => g.Id == gmailId && g.IsActive);

			if (gmail == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy Gmail đã liên kết.");
			}

			if (string.IsNullOrWhiteSpace(gmail.RefreshToken))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Tài khoản Gmail này không có refresh token để làm mới access token.");
			}

			var formData = new List<KeyValuePair<string, string>>
			{
				new("client_id", _gmailOptions.ClientId),
				new("client_secret", _gmailOptions.ClientSecret),
				new("refresh_token", gmail.RefreshToken),
				new("grant_type", "refresh_token")
			};

			var formContent = new FormUrlEncodedContent(formData);
			var response = await _httpClient.PostAsync(_gmailOptions.TokenUrl, formContent);

			if (!response.IsSuccessStatusCode)
			{
				var errorContent = await response.Content.ReadAsStringAsync();
				throw new BaseException(StatusCodes.Status502BadGateway, $"Không thể refresh access token từ Google. Chi tiết: {errorContent}");
			}

			var jsonResponse = await response.Content.ReadAsStringAsync();
			var tokenResponse = JsonSerializer.Deserialize<GmailTokenResponse>(jsonResponse, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
			{
				throw new BaseException(StatusCodes.Status502BadGateway, "Không thể phân tích dữ liệu refresh token từ Google.");
			}

			gmail.AccessToken = tokenResponse.AccessToken;

			if (!string.IsNullOrWhiteSpace(tokenResponse.RefreshToken))
			{
				gmail.RefreshToken = tokenResponse.RefreshToken;
			}

			if (tokenResponse.ExpiresIn > 0)
			{
				gmail.TokenExpiry = DateTimeOffset.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
			}

			await _unitOfWork.GetRepository<Gmail>().UpdateAsync(gmail);
			await _unitOfWork.SaveAsync();

			return gmail.AccessToken;
		}

		public async Task<GmailMessageDetailResponse> GetMessageDetailAsync(string accessToken, string messageId)
		{
			var messageUrl = $"{_gmailOptions.MessagesUrl}/{messageId}?format=full";
			var request = new HttpRequestMessage(HttpMethod.Get, messageUrl);
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

			var response = await _httpClient.SendAsync(request);

			if (!response.IsSuccessStatusCode)
			{
				var errorContent = await response.Content.ReadAsStringAsync();
				throw new BaseException(StatusCodes.Status502BadGateway, $"Không thể lấy chi tiết email từ Gmail. Chi tiết: {errorContent}");
			}

			var jsonResponse = await response.Content.ReadAsStringAsync();
			var messageDetail = JsonSerializer.Deserialize<GmailMessageDetailResponse>(jsonResponse, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			if (messageDetail == null)
			{
				throw new BaseException(StatusCodes.Status502BadGateway, "Không thể phân tích chi tiết email từ Gmail.");
			}

			return messageDetail;
		}

		public string DecodeBodyData(string base64Url)
		{
			if (string.IsNullOrEmpty(base64Url))
			{
				return string.Empty;
			}

			var base64 = base64Url.Replace('-', '+').Replace('_', '/');

			switch (base64.Length % 4)
			{
				case 2: base64 += "=="; break;
				case 3: base64 += "="; break;
			}

			try
			{
				var bytes = Convert.FromBase64String(base64);
				return Encoding.UTF8.GetString(bytes);
			}
			catch
			{
				return string.Empty;
			}
		}

		public async Task<GmailMessageContentResponse> GetMessageContentAsync(Guid gmailId, string messageId)
		{
			var gmail = await _unitOfWork.GetRepository<Gmail>()
				.Entities.FirstOrDefaultAsync(g => g.Id == gmailId && g.IsActive);

			if (gmail == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy Gmail đã liên kết.");
			}

			var accessToken = await EnsureValidAccessTokenAsync(gmail);
			var detail = await GetMessageDetailAsync(accessToken, messageId);

			var subject = string.Empty;
			var from = string.Empty;
			var html = string.Empty;
			var plain = string.Empty;

			if (detail.Payload != null)
			{
				foreach (var header in detail.Payload.Headers)
				{
					if (header.Name.Equals("Subject", StringComparison.OrdinalIgnoreCase))
					{
						subject = header.Value;
					}
					else if (header.Name.Equals("From", StringComparison.OrdinalIgnoreCase))
					{
						from = header.Value;
					}
				}

				ExtractHtml(detail.Payload, ref html);
				if (!string.IsNullOrEmpty(html))
				{
					html = html.TrimEnd('\r', '\n');
				}
			}

			return new GmailMessageContentResponse
			{
				Subject = subject,
				From = from,
				Html = html
			};
		}

		private void ExtractHtml(GmailMessagePayload payload, ref string html)
		{
			if (payload.Parts != null && payload.Parts.Count > 0)
			{
				foreach (var part in payload.Parts)
				{
					ExtractHtmlFromPart(part, ref html);
				}
			}
			else if (payload.Body != null && !string.IsNullOrEmpty(payload.Body.Data))
			{
				if (string.IsNullOrEmpty(html))
				{
					html = DecodeBodyData(payload.Body.Data);
				}
			}
		}

		private void ExtractHtmlFromPart(GmailMessagePart part, ref string html)
		{
			if (part.MimeType == "text/html" && part.Body != null && !string.IsNullOrEmpty(part.Body.Data))
			{
				if (string.IsNullOrEmpty(html))
				{
					html = DecodeBodyData(part.Body.Data);
				}
			}

			if (part.Parts != null && part.Parts.Count > 0)
			{
				foreach (var nestedPart in part.Parts)
				{
					ExtractHtmlFromPart(nestedPart, ref html);
				}
			}
		}

		public async Task WatchAsync(Guid gmailId)
	{
		_logger.LogInformation("[WatchAsync] Bắt đầu đăng ký watch cho GmailId: {GmailId}", gmailId);
		
		var gmail = await _unitOfWork.GetRepository<Gmail>()
			.Entities.FirstOrDefaultAsync(g => g.Id == gmailId && g.IsActive);

		if (gmail == null)
		{
			_logger.LogWarning("[WatchAsync] Không tìm thấy Gmail với GmailId: {GmailId}", gmailId);
			throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy Gmail đã liên kết.");
		}

		_logger.LogInformation("[WatchAsync] Tìm thấy Gmail: {Email}", gmail.Address);

		var topicName = _gmailOptions.TopicName;
		if (string.IsNullOrWhiteSpace(topicName))
		{
			_logger.LogError("[WatchAsync] TopicName không được cấu hình trong appsettings");
			throw new BaseException(StatusCodes.Status500InternalServerError, "TopicName chưa được cấu hình cho Gmail watch.");
		}

		_logger.LogInformation("[WatchAsync] TopicName: {TopicName}", topicName);

		var watchLabelIds = (_gmailOptions.WatchLabelIds != null && _gmailOptions.WatchLabelIds.Count > 0)
			? _gmailOptions.WatchLabelIds
			: new List<string> { "INBOX" };

		_logger.LogInformation("[WatchAsync] LabelIds: {LabelIds}", string.Join(", ", watchLabelIds));

		var url = _gmailOptions.WatchUrl;
		_logger.LogInformation("[WatchAsync] Watch URL: {WatchUrl}", url);

		var body = new
		{
			topicName = topicName,
			labelIds = watchLabelIds
		};

		var bodyJson = JsonSerializer.Serialize(body);
		_logger.LogDebug("[WatchAsync] Request Body: {Body}", bodyJson);

		var accessToken = await EnsureValidAccessTokenAsync(gmail);
		_logger.LogDebug("[WatchAsync] AccessToken được làm mới thành công");

		var content = new StringContent(bodyJson, Encoding.UTF8, "application/json");

		var request = new HttpRequestMessage(HttpMethod.Post, url);
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
		request.Content = content;

		_logger.LogInformation("[WatchAsync] Gửi request đến Gmail API...");
		var response = await _httpClient.SendAsync(request);
		var responseText = await response.Content.ReadAsStringAsync();

		_logger.LogInformation("[WatchAsync] Response Status: {StatusCode}", response.StatusCode);
		_logger.LogDebug("[WatchAsync] Response Body: {ResponseBody}", responseText);

		if (!response.IsSuccessStatusCode)
		{
			_logger.LogError("[WatchAsync] Đăng ký watch thất bại. Status: {StatusCode}, Response: {Response}", 
				response.StatusCode, responseText);
			throw new BaseException(StatusCodes.Status502BadGateway, $"Gmail watch đăng ký thất bại: {response.StatusCode} - {responseText}");
		}

		_logger.LogInformation("[WatchAsync] Đăng ký watch thành công cho Gmail: {Email}", gmail.Address);
	}

		
		private string ExtractFirstBodyDataFromPart(GmailMessagePart part)
		{
			if (part == null)
			{
				return string.Empty;
			}

			if (part.Parts != null)
			{
				foreach (var nested in part.Parts)
				{
					var found = ExtractFirstBodyDataFromPart(nested);
					if (!string.IsNullOrEmpty(found))
					{
						return found;
					}
				}
			}

			return string.Empty;
		}

		public async Task<GmailHistoryResult> GetMessageIdsFromHistoryAsync(Guid gmailId, string startHistoryId)
		{
			var gmail = await _unitOfWork.GetRepository<Gmail>()
				.Entities.FirstOrDefaultAsync(g => g.Id == gmailId && g.IsActive);

			if (gmail == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy Gmail đã liên kết.");
			}

			var accessToken = await EnsureValidAccessTokenAsync(gmail);
			return await GetMessageIdsFromHistoryInternalAsync(accessToken, startHistoryId);
		}

		public (string subject, string from, string bodyText, List<string> attachments) ParseMessageContent(GmailMessageDetailResponse messageDetail)
		{
			var subject = string.Empty;
			var from = string.Empty;
			var bodyText = string.Empty;
			var attachments = new List<string>();

			if (messageDetail.Payload == null)
			{
				return (subject, from, bodyText, attachments);
			}

			foreach (var header in messageDetail.Payload.Headers)
			{
				if (header.Name.Equals("Subject", StringComparison.OrdinalIgnoreCase))
				{
					subject = header.Value;
				}
				else if (header.Name.Equals("From", StringComparison.OrdinalIgnoreCase))
				{
					from = header.Value;
				}
			}

			ExtractBodyAndAttachments(messageDetail.Payload, ref bodyText, ref attachments);

			return (subject, from, bodyText, attachments);
		}

		private void ExtractBodyAndAttachments(GmailMessagePayload payload, ref string bodyText, ref List<string> attachments)
		{
			if (payload.Parts != null && payload.Parts.Count > 0)
			{
				foreach (var part in payload.Parts)
				{
					ExtractBodyAndAttachmentsFromPart(part, ref bodyText, ref attachments);
				}
			}
			else if (payload.Body != null && !string.IsNullOrEmpty(payload.Body.Data))
			{
				bodyText += DecodeBodyData(payload.Body.Data);
			}
		}

		private void ExtractBodyAndAttachmentsFromPart(GmailMessagePart part, ref string bodyText, ref List<string> attachments)
		{
			if (!string.IsNullOrEmpty(part.Body?.AttachmentId))
			{
				attachments.Add(part.Body.AttachmentId);
			}

			if (part.MimeType == "text/plain" && part.Body != null && !string.IsNullOrEmpty(part.Body.Data))
			{
				bodyText += DecodeBodyData(part.Body.Data);
			}

			if (part.Parts != null && part.Parts.Count > 0)
			{
				foreach (var nestedPart in part.Parts)
				{
					ExtractBodyAndAttachmentsFromPart(nestedPart, ref bodyText, ref attachments);
				}
			}
		}

		private async Task<string> EnsureValidAccessTokenAsync(Gmail gmail)
		{
			if (gmail.TokenExpiry.HasValue && gmail.TokenExpiry.Value > DateTimeOffset.UtcNow.AddSeconds(60))
			{
				return gmail.AccessToken;
			}

			return await RefreshAccessTokenAsync(gmail.Id);
		}

		private async Task<GmailHistoryResult> GetMessageIdsFromHistoryInternalAsync(string accessToken, string startHistoryId)
		{
			var historyUrl = _gmailOptions.HistoryUrl;
			var url = $"{historyUrl}?startHistoryId={Uri.EscapeDataString(startHistoryId)}";
			var request = new HttpRequestMessage(HttpMethod.Get, url);
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

			var response = await _httpClient.SendAsync(request);

			if (!response.IsSuccessStatusCode)
			{
				var errorContent = await response.Content.ReadAsStringAsync();
				throw new BaseException(StatusCodes.Status502BadGateway, $"Không thể lấy lịch sử email từ Gmail. Chi tiết: {errorContent}");
			}

			var jsonResponse = await response.Content.ReadAsStringAsync();
			var historyResponse = JsonSerializer.Deserialize<GmailHistoryResponse>(jsonResponse, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			if (historyResponse == null)
			{
				throw new BaseException(StatusCodes.Status502BadGateway, "Không thể phân tích lịch sử email từ Gmail.");
			}

			var messageIds = new HashSet<string>();

			foreach (var historyItem in historyResponse.History)
			{
				if (historyItem.Messages != null)
				{
					foreach (var msg in historyItem.Messages)
					{
						if (!string.IsNullOrEmpty(msg.Id))
						{
							messageIds.Add(msg.Id);
						}
					}
				}

				if (historyItem.MessagesAdded != null)
				{
					foreach (var msgAdded in historyItem.MessagesAdded)
					{
						if (msgAdded.Message != null && !string.IsNullOrEmpty(msgAdded.Message.Id))
						{
							messageIds.Add(msgAdded.Message.Id);
						}
					}
				}

				if (historyItem.MessagesDeleted != null)
				{
					foreach (var msgDeleted in historyItem.MessagesDeleted)
					{
						if (msgDeleted.Message != null && !string.IsNullOrEmpty(msgDeleted.Message.Id))
						{
							messageIds.Add(msgDeleted.Message.Id);
						}
					}
				}

				if (historyItem.LabelsAdded != null)
				{
					foreach (var labelAdded in historyItem.LabelsAdded)
					{
						if (labelAdded.Message != null && !string.IsNullOrEmpty(labelAdded.Message.Id))
						{
							messageIds.Add(labelAdded.Message.Id);
						}
					}
				}

				if (historyItem.LabelsRemoved != null)
				{
					foreach (var labelRemoved in historyItem.LabelsRemoved)
					{
						if (labelRemoved.Message != null && !string.IsNullOrEmpty(labelRemoved.Message.Id))
						{
							messageIds.Add(labelRemoved.Message.Id);
						}
					}
				}
			}

			return new GmailHistoryResult
			{
				MessageIds = messageIds.ToList(),
				LatestHistoryId = string.IsNullOrWhiteSpace(historyResponse.HistoryId) ? startHistoryId : historyResponse.HistoryId
			};
		}
	}
}
