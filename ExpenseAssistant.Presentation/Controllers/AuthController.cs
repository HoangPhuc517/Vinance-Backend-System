
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/auth")]
	[ApiController]
	public class AuthController(ISender sender) : ControllerBase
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
		public async Task<ActionResult<string>> ConfirmEmail([FromQuery] ConfirmEmailRequest request)
		{
			var command = new ConfirmEmailCommand(request);

			var result = await sender.Send(command);
			return result;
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
		public async Task<ActionResult<AuthenResponse>> OAuthCallback(OAuthProvider provider)
		{
			var authenticateResult = await HttpContext.AuthenticateAsync(provider.ToString());
			if (!authenticateResult.Succeeded)
				throw new BaseException(StatusCodes.Status400BadRequest, $"{provider} authentication failed");

			var command = new OAuthLoginCommand(authenticateResult, provider);
			var result = await sender.Send(command);
			return result;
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
	}
}
