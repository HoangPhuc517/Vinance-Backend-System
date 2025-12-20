namespace ExpenseAssistant.Application.DTOs.Requests.Auth
{
	public class ResetPasswordRequest
	{
		[Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
		[EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
		public string Email { get; set; } = null!;

		[Required(ErrorMessage = "Token xác thực là bắt buộc")]
		public string ResetToken { get; set; } = null!;

		[Required(ErrorMessage = "Mật khẩu mới là bắt buộc")]
		[StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
		public string NewPassword { get; set; } = null!;

		[Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
		[Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
		public string ConfirmPassword { get; set; } = null!;
	}
}

