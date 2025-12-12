using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Application.Services
{
	public interface IGmailScannerService
	{
		Task<string> LinkGmailAsync(Guid userId);
		Task<GmailTokenResponse> ExchangeCodeForTokenAsync(string code, string state);
		Task<string> RefreshAccessTokenAsync(Guid gmailId);
		Task<GoogleUserInfoResponse> GetUserProfileAsync(string accessToken);
		Guid? DecodeUserIdFromState(string state);
		Task<GmailMessageDetailResponse> GetMessageDetailAsync(string accessToken, string messageId);
		string DecodeBodyData(string base64Url);
		Task WatchAsync(Guid gmailId);
		Task<GmailHistoryResult> GetMessageIdsFromHistoryAsync(Guid gmailId, string startHistoryId);
		(string subject, string from, string bodyText, List<string> attachments) ParseMessageContent(GmailMessageDetailResponse messageDetail);
		Task<GmailMessageContentResponse> GetMessageContentAsync(Guid gmailId, string messageId);
	}
}
