using System.Security.Claims;

namespace ExpenseAssistant.Application.Services
{
	public interface IJwtTokenService
	{
		Task<string> GenerateJwtToken(User user);
		Task<string> GenerateRefreshToken(User user, bool rememberMe = false);
		ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
	}
}
