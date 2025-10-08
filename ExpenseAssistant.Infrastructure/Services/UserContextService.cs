using ExpenseAssistant.Application.Services;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class UserContextService : IUserContextService
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public UserContextService(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public Guid? GetUserId()
		{
			var user = _httpContextAccessor.HttpContext?.User;
			if (user?.Identity?.IsAuthenticated != true) return null;
			var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
				   ?? user.FindFirst("sub")?.Value;
			return Guid.TryParse(id, out var guid) ? guid : null;
		}

		public string? GetEmail()
		{
			var user = _httpContextAccessor.HttpContext?.User;
			if (user?.Identity?.IsAuthenticated != true) return null;
			return user.FindFirst(ClaimTypes.Email)?.Value
				?? user.FindFirst("email")?.Value;
		}

		public string? GetUserName()
		{
			var user = _httpContextAccessor.HttpContext?.User;
			if (user?.Identity?.IsAuthenticated != true) return null;
			return user.Identity?.Name
				?? user.FindFirst(ClaimTypes.Name)?.Value
				?? user.FindFirst("name")?.Value;
		}

		public IEnumerable<string> GetRoles()
		{
			var user = _httpContextAccessor.HttpContext?.User;
			if (user?.Identity?.IsAuthenticated != true) return Enumerable.Empty<string>();
			return user.Claims
				.Where(c => c.Type == ClaimTypes.Role || c.Type == "role" || c.Type == "roles")
				.Select(c => c.Value)
				.Distinct()
				.ToArray();
		}

		public string? GetClaim(string claimType)
		{
			var user = _httpContextAccessor.HttpContext?.User;
			if (user?.Identity?.IsAuthenticated != true) return null;
			return user.FindFirst(claimType)?.Value;
		}

		public IDictionary<string, string> GetAllClaims()
		{
			var user = _httpContextAccessor.HttpContext?.User;
			if (user?.Identity?.IsAuthenticated != true) return new Dictionary<string, string>();
			return user.Claims
				.GroupBy(c => c.Type)
				.ToDictionary(g => g.Key, g => string.Join(",", g.Select(c => c.Value)));
		}

		public bool IsAuthenticated()
		{
			return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
		}

		public string? GetIpAddress()
		{
			var context = _httpContextAccessor.HttpContext;
			if (context == null) return null;
			var xff = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
			if (!string.IsNullOrWhiteSpace(xff))
			{
				return xff.Split(',').FirstOrDefault()?.Trim();
			}
			return context.Connection.RemoteIpAddress?.ToString();
		}
	}
}


