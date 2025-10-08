using ExpenseAssistant.Domain.Entities;
using System.Security.Claims;

namespace ExpenseAssistant.Application.Services
{
	public interface IJwtTokenService
	{
		Task<string> GenerateJwtToken(User user);
		Task<string> GenerateRefreshToken(User user);
		ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
	}
}
