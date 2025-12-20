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
			return request.Change2FARequest.Enable 
				? "Xác thực 2 yếu tố đã được bật" 
				: "Xác thực 2 yếu tố đã được tắt";
		}

		if (!request.Change2FARequest.Enable)
		{
			var disableResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
			if (disableResult.Succeeded)
			{
				return "Tắt xác thực 2 yếu tố thành công";
			}
			else
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Không thể tắt xác thực 2 yếu tố");
			}
		}
		else
		{
			var enableResult = await _userManager.SetTwoFactorEnabledAsync(user, true);
			if (enableResult.Succeeded)
			{
				return "Bật xác thực 2 yếu tố thành công";
			}
			else
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Không thể bật xác thực 2 yếu tố");
			}
		}
	}
	}
}
