namespace ExpenseAssistant.Application.DTOs.Responses.Auth
{
	public class AuthenResponse
    {
		public string? AccessToken { get; set; }
		public string? RefreshToken { get; set; }
		public bool Require2FA { get; set; } = false;
		public string? Message { get; set; }
	}
}
