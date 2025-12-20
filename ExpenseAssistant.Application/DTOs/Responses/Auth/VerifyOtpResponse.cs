namespace ExpenseAssistant.Application.DTOs.Responses.Auth
{
	public class VerifyOtpResponse
	{
		public string ResetToken { get; set; } = string.Empty;
		public string Message { get; set; } = string.Empty;
	}
}

