namespace ExpenseAssistant.Application.Handlers.Account
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthenResponse>
	{
		private readonly UserManager<User> _userManager;
		private readonly SignInManager<User> _signInManager;
		private readonly IJwtTokenService _jwtTokenService;
		private readonly ISMSService _smsService;
        private readonly IConfigSystemUtil _configSystem;
		private readonly IUnitOfWork _unitOfWork;

        public LoginCommandHandler(UserManager<User> userManager, SignInManager<User> signInManager, IJwtTokenService jwtTokenService, ISMSService smsService, IConfigSystemUtil configSystem, IUnitOfWork unitOfWork)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_jwtTokenService = jwtTokenService;
			_smsService = smsService;
            _configSystem = configSystem;
            _unitOfWork = unitOfWork;
        }

		public async Task<AuthenResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
		{

            var lockoutEnabled = await _configSystem.GetAsync<bool>("LockoutEnabled", true);
            var maxFailed = await _configSystem.GetAsync<int>("MaxFailedAttempts", 5);
            var lockoutMinutes = await _configSystem.GetAsync<int>("LockoutMinutes", 5);

            _userManager.Options.Lockout.MaxFailedAccessAttempts = maxFailed;
            _userManager.Options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(lockoutMinutes);

			var userCheck = await _unitOfWork.GetRepository<User>()
											 .Entities
											 .FirstOrDefaultAsync(_ => _.NormalizedEmail ==  request.LoginRequest.Email.ToUpper());
			if (userCheck != null && lockoutEnabled != userCheck.LockoutEnabled)
			{
                userCheck.LockoutEnabled = lockoutEnabled;
                await _userManager.UpdateAsync(userCheck);
				await _unitOfWork.SaveAsync();
            }

                User? user = await _userManager.FindByEmailAsync(request.LoginRequest.Email) ?? throw new KeyNotFoundException(ErrorMessages.ErrorMessageIncorrectEmail);

			if (!user.EmailConfirmed)
			{
				throw new InvalidOperationException(ErrorMessages.ErrorMessageInvalidEmail);
			}

			if (user.DeletedTime.HasValue)
			{
				throw new InvalidOperationException(ErrorMessages.ErrorMessageUserDeleted);
			}

			if (!user.IsActive)
			{
				user.IsActive = true;
			}

			var result = await _signInManager.PasswordSignInAsync(user, request.LoginRequest.Password, false, lockoutEnabled);

			if (result.Succeeded)
			{
				if (user.AccessFailedCount > 0)
				{
					await _userManager.ResetAccessFailedCountAsync(user);
				}

				string token = await _jwtTokenService.GenerateJwtToken(user);
				string refreshToken = await _jwtTokenService.GenerateRefreshToken(user, request.LoginRequest.RememberMe);
				await _userManager.UpdateAsync(user);
				user.LastAccessTime = DateTime.UtcNow;
                await _unitOfWork.SaveAsync();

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
                user.LastAccessTime = DateTime.UtcNow;
                await _unitOfWork.SaveAsync();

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
				if (lockoutEnabled)
				{
                    var remainingAttempts = maxFailed - user.AccessFailedCount;
                    throw new UnauthorizedAccessException(
                        $"Mật khẩu không đúng. Bạn còn {remainingAttempts} lần thử lại.");
                }

                throw new UnauthorizedAccessException("Mật khẩu không đúng.");


			}
		}

	}
}
