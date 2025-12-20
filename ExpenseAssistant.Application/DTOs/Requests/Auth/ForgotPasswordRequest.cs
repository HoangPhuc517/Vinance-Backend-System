namespace ExpenseAssistant.Application.DTOs.Requests.Auth
{
	public class ForgotPasswordRequest
	{
		[Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
		[EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
		public string Email { get; set; } = null!;
	}
}

