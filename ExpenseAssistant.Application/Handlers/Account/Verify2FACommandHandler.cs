using ExpenseAssistant.Application.DTOs.Responses.Auth;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Account
{
    public class Verify2FACommandHandler : IRequestHandler<Verify2FACommand, AuthenResponse>
	{
		private readonly UserManager<User> _userManager;
		private readonly IJwtTokenService _jwtTokenService;

		public Verify2FACommandHandler(UserManager<User> userManager, IJwtTokenService jwtTokenService)
		{
			_userManager = userManager;
			_jwtTokenService = jwtTokenService;
		}

		public async Task<AuthenResponse> Handle(Verify2FACommand request, CancellationToken cancellationToken)
		{
			var user = await _userManager.FindByEmailAsync(request.twoFA.Email)
				?? throw new BaseException(StatusCodes.Status404NotFound, "User not found");

			if (!user.TwoFactorEnabled)
				throw new BaseException(StatusCodes.Status400BadRequest, "Two-factor authentication is not enabled");

			var isValid = await _userManager.VerifyTwoFactorTokenAsync(
				user,
				TokenOptions.DefaultPhoneProvider,
				request.twoFA.OTPCode
			);

			if (!isValid)
				throw new BaseException(StatusCodes.Status400BadRequest, "Invalid two-factor authentication code");

			if (user.AccessFailedCount > 0)
			{
				await _userManager.ResetAccessFailedCountAsync(user);
			}

			string token = await _jwtTokenService.GenerateJwtToken(user);
			string refreshToken = await _jwtTokenService.GenerateRefreshToken(user);
			await _userManager.UpdateAsync(user);

			return new AuthenResponse
			{
				AccessToken = token,
				RefreshToken = refreshToken,
				Require2FA = false,
				Message = SuccessMessages.LOGIN_SUCCESSFUL
			};
		}

	}
}
