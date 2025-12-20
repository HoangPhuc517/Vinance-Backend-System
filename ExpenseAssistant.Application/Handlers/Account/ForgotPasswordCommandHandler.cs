namespace ExpenseAssistant.Application.Handlers.Account
{
	public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, string>
	{
		private readonly UserManager<User> _userManager;
		private readonly ISMSService _smsService;

		public ForgotPasswordCommandHandler(UserManager<User> userManager, ISMSService smsService)
		{
			_userManager = userManager;
			_smsService = smsService;
		}

		public async Task<string> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
		{
			var user = await _userManager.FindByEmailAsync(request.ForgotPasswordRequest.Email);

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

			if (string.IsNullOrEmpty(user.PhoneNumber))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessagePhoneRequired);
			}

			// Generate OTP code for password reset
			var code = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider);

			// Send OTP via SMS
			var message = await _smsService.SendTwoFactorCodeAsync(user.PhoneNumber, code);

			return message;
		}
	}
}

