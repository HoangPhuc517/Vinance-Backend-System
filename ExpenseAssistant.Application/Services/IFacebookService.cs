

using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Application.Services
{
    public interface IFacebookService
	{
		Task<FacebookUserInfo> GetUserInfoAsync(string accessToken);
		Task<AuthenResponse?> LoginWithFacebookAsync(string accessToken);
		Task<string> RegisterWithFacebookAsync(string accessToken);
	}
}
