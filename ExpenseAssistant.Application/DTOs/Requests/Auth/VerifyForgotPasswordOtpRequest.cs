namespace ExpenseAssistant.Application.DTOs.Requests.Auth
{
	public class VerifyForgotPasswordOtpRequest
	{
		[Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
		[EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
		public string Email { get; set; } = null!;

		[Required(ErrorMessage = ErrorMessages.ErrorMessageOTPRequired)]
		[StringLength(6, MinimumLength = 6, ErrorMessage = ErrorMessages.ErrorMessageOTPLengthFormat)]
		[RegularExpression(@"^\d{6}$", ErrorMessage = ErrorMessages.ErrorMessageOTPDigitFormat)]
		public string OTPCode { get; set; } = null!;
	}
}

