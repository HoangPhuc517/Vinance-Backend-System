namespace ExpenseAssistant.Application.DTOs.Requests.Auth
{
	public class ChangeTwoFactorRequest
	{
		[Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
		[EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
		public string Email { get; set; } 
		public bool Enable { get; set; } 
	}
}
