namespace ExpenseAssistant.Application.Handlers.Account
{
	public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, string>
	{
		private readonly UserManager<User> _userManager;

		public ResetPasswordCommandHandler(UserManager<User> userManager)
		{
			_userManager = userManager;
		}

		public async Task<string> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
		{
			var user = await _userManager.FindByEmailAsync(request.ResetPasswordRequest.Email);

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

			// Reset password using the token from OTP verification
			var result = await _userManager.ResetPasswordAsync(
				user, 
				request.ResetPasswordRequest.ResetToken, 
				request.ResetPasswordRequest.NewPassword
			);

			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors.Select(e => e.Description));
				throw new BaseException(StatusCodes.Status400BadRequest, $"Đặt lại mật khẩu thất bại: {errors}");
			}

			// Reset access failed count if any
			if (user.AccessFailedCount > 0)
			{
				await _userManager.ResetAccessFailedCountAsync(user);
			}

			return "Đặt lại mật khẩu thành công";
		}
	}
}

