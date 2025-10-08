using ExpenseAssistant.Domain.Bases;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Account
{
	public class Change2FACommandHandler : IRequestHandler<Change2FACommand, string>
	{
		private readonly UserManager<User> _userManager;

		public Change2FACommandHandler(UserManager<User> userManager)
		{
			_userManager = userManager;
		}

		public async Task<string> Handle(Change2FACommand request, CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(request.Change2FARequest.Email))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Email is required");
			}
			var user = await _userManager.FindByEmailAsync(request.Change2FARequest.Email) ??
					throw new BaseException(StatusCodes.Status400BadRequest, "User not found");

			if (!user.EmailConfirmed)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Email not confirmed");
			}

			if (request.Change2FARequest.Enable == user.TwoFactorEnabled)
			{
				return request.Change2FARequest.Enable ? "Two-factor authentication is already enabled" : "Two-factor authentication is already disabled";
			}

			if (!request.Change2FARequest.Enable)
			{
				var disableResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
				if (disableResult.Succeeded)
				{
					return "Two-factor authentication disabled successfully";
				}
				else
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Failed to disable two-factor authentication");
				}
			}
			else
			{
				var enableResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
				if (enableResult.Succeeded)
				{
					return "Two-factor authentication enabled successfully";
				}
				else
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Failed to enable two-factor authentication");
				}
			}
		}
	}
}
