
using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Application.Handlers.Account
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthenResponse>
	{
		private readonly UserManager<User> _userManager;
		private readonly SignInManager<User> _signInManager;
		private readonly IJwtTokenService _jwtTokenService;
		private readonly ISMSService _smsService;

		public LoginCommandHandler(UserManager<User> userManager, SignInManager<User> signInManager, IJwtTokenService jwtTokenService, ISMSService smsService)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_jwtTokenService = jwtTokenService;
			_smsService = smsService;
		}

		public async Task<AuthenResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
		{

			User? user = await _userManager.FindByEmailAsync(request.LoginRequest.Email) ?? throw new KeyNotFoundException(ErrorMessages.ErrorMessageIncorrectEmail);

			if (!user.EmailConfirmed)
			{
				throw new InvalidOperationException(ErrorMessages.ErrorMessageInvalidEmail);
			}

			if (user.DeletedTime.HasValue)
			{
				throw new InvalidOperationException(ErrorMessages.ErrorMessageUserDeleted);
			}

			if (user.IsActive != true)
			{
				throw new InvalidOperationException(ErrorMessages.ErrorMessageUserIsUnactive);
			}

			var result = await _signInManager.PasswordSignInAsync(user, request.LoginRequest.Password, false, true);

			if (result.Succeeded)
			{
				if (user.AccessFailedCount > 0)
				{
					await _userManager.ResetAccessFailedCountAsync(user);
				}

				string token = await _jwtTokenService.GenerateJwtToken(user);
				string refreshToken = await _jwtTokenService.GenerateRefreshToken(user, request.LoginRequest.RememberMe);
				await _userManager.UpdateAsync(user);

				return new AuthenResponse
				{
					AccessToken = token,
					RefreshToken = refreshToken,
					Require2FA = false,
					Message = SuccessMessages.LOGIN_SUCCESSFUL
				};
			}
			else if (result.RequiresTwoFactor)
			{

				if (string.IsNullOrEmpty(user.PhoneNumber))
				{
					throw new UnauthorizedAccessException(ErrorMessages.ErrorMessagePhoneRequired);
				}

				var code = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider);

				var message = await _smsService.SendTwoFactorCodeAsync(user.PhoneNumber, code);

				return new AuthenResponse
				{
					Require2FA = true,
					Message = message
				};
			}
			else if (result.IsLockedOut)
			{
				var remainingTime = user.LockoutEnd!.Value - DateTimeOffset.UtcNow;
				var minutes = (int)remainingTime.TotalMinutes;
				var seconds = (int)remainingTime.TotalSeconds % 60;
				throw new UnauthorizedAccessException(
					$"Tài khoản đã bị khóa do đăng nhập sai quá nhiều lần. Vui lòng thử lại sau {minutes} phút {seconds} giây.");
			}
			else
			{
				var remainingAttempts = 5 - user.AccessFailedCount;
				throw new UnauthorizedAccessException(
					$"Mật khẩu không đúng. Bạn còn {remainingAttempts} lần thử lại.");
			}
		}

	}
}
