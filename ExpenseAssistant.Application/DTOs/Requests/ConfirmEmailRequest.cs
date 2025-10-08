namespace ExpenseAssistant.Application.DTOs.Requests
{
	public class ConfirmEmailRequest
	{
		[Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
		[EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
		public string email { get; set; }

		[Required(ErrorMessage = ErrorMessages.ErrorMessageTokenRequired)]
		public string token { get; set; }
	}
}
