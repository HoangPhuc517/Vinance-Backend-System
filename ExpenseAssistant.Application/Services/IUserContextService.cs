namespace ExpenseAssistant.Application.Services
{
	public interface IUserContextService
	{
		Guid? GetUserId();
		string? GetEmail();
		string? GetUserName();
		IEnumerable<string> GetRoles();
		string? GetClaim(string claimType);
		IDictionary<string, string> GetAllClaims();
		bool IsAuthenticated();
		string? GetIpAddress();
	}
}


