namespace ExpenseAssistant.Application.DTOs.Requests.Auth
{
	public class RegisterRequest
	{

		[Required(ErrorMessage = ErrorMessages.ErrorMessageLastNameRequired)]
		[MinLength(2, ErrorMessage = ErrorMessages.ErrorMessageInvalidNameLength)]
		[MaxLength(50, ErrorMessage = ErrorMessages.ErrorMessageInvalidNameLength)]
		public string FullName { get; set; } = null!;

		[Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
		[EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
		public string Email { get; set; } = null!;

		[Required(ErrorMessage = ErrorMessages.ErrorMessagePhoneRequired)]
		[Phone(ErrorMessage = ErrorMessages.ErrorMessageInvalidPhoneFormat)]
		[RegularExpression(@"^0([0-9]{9})$", ErrorMessage = ErrorMessages.ErrorMessageInvalidPhoneFormat)]
		public string PhoneNumber { get; set; } = null!;

		[Required(ErrorMessage = ErrorMessages.ErrorMessagePasswordRequired)]
		[MinLength(8, ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
		[MaxLength(50, ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
		[RegularExpression(@"^(?=.*[A-Z])(?=.*[\W_]).{8,}$", ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
		public string Password { get; set; } = null!;
	
	}
}
