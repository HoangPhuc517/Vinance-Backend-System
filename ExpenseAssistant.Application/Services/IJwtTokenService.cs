using ExpenseAssistant.Application.DTOs.Responses.Auth;
using System.Security.Claims;

namespace ExpenseAssistant.Application.Services
{
	public interface IJwtTokenService
	{
		Task<string> GenerateJwtToken(User user);
		Task<string> GenerateRefreshToken(User user, bool rememberMe = false);
		ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
		Task<AuthenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
		Task RevokeRefreshTokenAsync(User user);
	}
}
