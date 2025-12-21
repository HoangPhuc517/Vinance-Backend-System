using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Application.Handlers.Account
{
	public class VerifyForgotPasswordOtpCommandHandler : IRequestHandler<VerifyForgotPasswordOtpCommand, VerifyOtpResponse>
	{
		private readonly UserManager<User> _userManager;

		public VerifyForgotPasswordOtpCommandHandler(UserManager<User> userManager)
		{
			_userManager = userManager;
		}

		public async Task<VerifyOtpResponse> Handle(VerifyForgotPasswordOtpCommand request, CancellationToken cancellationToken)
		{
			var user = await _userManager.FindByEmailAsync(request.Request.Email);

			if (user == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.USER_NOT_FOUND);
			}

			if (!user.EmailConfirmed)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidEmail);
			}

			if (user.DeletedTime.HasValue)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageUserDeleted);
			}

			// Verify OTP code
			var isValid = await _userManager.VerifyTwoFactorTokenAsync(
				user,
				TokenOptions.DefaultPhoneProvider,
				request.Request.OTPCode
			);

			if (!isValid)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidOTP);
			}

			// Generate password reset token after OTP verification
			var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

			return new VerifyOtpResponse
			{
				ResetToken = resetToken,
				Message = "Xác thực OTP thành công"
			};
		}
	}
}

