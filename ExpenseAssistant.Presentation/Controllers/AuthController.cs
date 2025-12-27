
using ExpenseAssistant.Application.DTOs.Requests;
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.DTOs.Responses.Auth;
using ExpenseAssistant.Application.Services;
using ExpenseAssistant.Domain.Options;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/auth")]
	[ApiController]
	public class AuthController(ISender sender, IJwtTokenService jwtTokenService, IUserContextService userContextService, UserManager<User> userManager, IOptions<OAuthOptions> oauthOptions, IOptions<SendGridOptions> emailOptions) : ControllerBase
	{
		[HttpPost("login")]
		[SwaggerRequestExample(typeof(LoginRequest), typeof(LoginRequestExample))]
		public async Task<ActionResult<AuthenResponse>> Login(LoginRequest model)
		{
			var command = new LoginCommand(model);

			var result = await sender.Send(command);
			return result;
		}

		[HttpPost("register")]
		public async Task<ActionResult<string>> RegisterAccount(RegisterRequest model)
		{
			var command = new RegisterCommand(model);

			var result = await sender.Send(command);
			return result;
		}

		[AllowAnonymous]
		[HttpGet("confirm-email")]
		public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailRequest request)
		{
			var command = new ConfirmEmailCommand(request);

			var result = await sender.Send(command);
			var returnLink = emailOptions.Value;
            if (result == SuccessMessages.SuccessMessageConfirmEmail)
			{
				return Redirect(returnLink.ConfirmSuccessReturn);
			}
			else
			{
				return Redirect(returnLink.ConfirmFailReturn);
            }
        }

		[HttpGet("oauth-login")]
		public IActionResult OAuthLogin(OAuthProvider provider)
		{
			var properties = new AuthenticationProperties
			{
				RedirectUri = Url.Action("OAuthCallback", new { provider })
			};

			return Challenge(properties, provider.ToString());
		}

		[HttpGet("oauth-callback")]
		public async Task<IActionResult> OAuthCallback(OAuthProvider provider)
		{
			var authenticateResult = await HttpContext.AuthenticateAsync(provider.ToString());
			var callbackUrl = oauthOptions.Value.CallbackDeepLinkUrl;

			if (!authenticateResult.Succeeded)
			{
				var errorUrl = $"{callbackUrl}?error={Uri.EscapeDataString($"{provider} authentication failed")}";
				return Redirect(errorUrl);
			}

			var command = new OAuthLoginCommand(authenticateResult, provider);
			var result = await sender.Send(command);

			var redirectUrl = $"{callbackUrl}?accessToken={Uri.EscapeDataString(result.AccessToken)}&refreshToken={Uri.EscapeDataString(result.RefreshToken)}";
			return Redirect(redirectUrl);
		}



		[HttpPost("verify-2fa")]
		public async Task<ActionResult<AuthenResponse>> VerifyTwoFactor(VerifyTwoFactorRequest request)
		{
			var command = new Verify2FACommand(request);

			var result = await sender.Send(command);

			return result;
		}


	[HttpPut("change-2fa")]
	public async Task<ActionResult<string>> EnableTwoFactor([FromQuery] ChangeTwoFactorRequest request)
	{
		var command = new Change2FACommand(request);

		var result = await sender.Send(command);

		return result;
	}

	[AllowAnonymous]
	[HttpPost("forgot-password")]
	public async Task<ActionResult<string>> ForgotPassword(ForgotPasswordRequest request)
	{
		var command = new ForgotPasswordCommand(request);

		var result = await sender.Send(command);

		return result;
	}

	[AllowAnonymous]
	[HttpPost("verify-forgot-password-otp")]
	public async Task<ActionResult<VerifyOtpResponse>> VerifyForgotPasswordOtp(VerifyForgotPasswordOtpRequest request)
	{
		var command = new VerifyForgotPasswordOtpCommand(request);

		var result = await sender.Send(command);

		return result;
	}

	[AllowAnonymous]
	[HttpPost("reset-password")]
	public async Task<ActionResult<string>> ResetPassword(ResetPasswordRequest request)
	{
		var command = new ResetPasswordCommand(request);

		var result = await sender.Send(command);

		return result;
	}

	[AllowAnonymous]
	[HttpPost("refresh-token")]
	public async Task<ActionResult<AuthenResponse>> RefreshToken(RefreshTokenRequest request)
	{
		var result = await jwtTokenService.RefreshTokenAsync(request.RefreshToken);

		return result;
	}

		[Authorize]
		[HttpPost("logout")]
		public async Task<ActionResult<string>> Logout()
		{
			var userId = userContextService.GetUserId();
			if (userId == null || userId == Guid.Empty)
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
			}

			var user = await userManager.FindByIdAsync(userId.Value.ToString());
			if (user == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.USER_NOT_FOUND);
			}

			await jwtTokenService.RevokeRefreshTokenAsync(user);
			await userManager.UpdateAsync(user);

			return Ok(new { message = SuccessMessages.SUCCESS });
		}
	}
}
