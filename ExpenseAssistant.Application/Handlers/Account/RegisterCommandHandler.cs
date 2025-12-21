namespace ExpenseAssistant.Application.Handlers.Account
{
	public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
	{
		private readonly IEmailService _emailService;
		private readonly ILogger<RegisterCommandHandler> _logger;
		private readonly UserManager<User> _userManager;
		private readonly RoleManager<IdentityRole<Guid>> _roleManager;
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
        private readonly IConfigSystemUtil _configSystem;

        public RegisterCommandHandler(IEmailService emailService, ILogger<RegisterCommandHandler> logger, UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, IMapper mapper, IUnitOfWork unitOfWork, IConfigSystemUtil configSystem)
		{
			_emailService = emailService;
			_logger = logger;
			_userManager = userManager;
			_roleManager = roleManager;
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_configSystem = configSystem;
		}

		public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
		{
			#region Duplicate Check

			User? user = await _userManager.FindByEmailAsync(request.RegisterRequest.Email);

			if (user != null)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageEmailTaken);
			}

			if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.RegisterRequest.PhoneNumber))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessagePhoneTaken);
			}
			#endregion

			_unitOfWork.BeginTransaction();
			try
			{
                var lockoutEnabled = await _configSystem.GetAsync<bool>("LockoutEnabled", true);
                var maxFailed = await _configSystem.GetAsync<int>("MaxFailedAttempts", 5);
                var lockoutMinutes = await _configSystem.GetAsync<int>("LockoutMinutes", 5);

                _userManager.Options.Lockout.MaxFailedAccessAttempts = maxFailed;
                _userManager.Options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(lockoutMinutes);


                User? newUser = _mapper.Map<User>(request.RegisterRequest);

				newUser.IsActive = true;
				newUser.CreatedTime = DateTimeOffset.UtcNow; 
				newUser.LastUpdatedTime = newUser.CreatedTime;
				newUser.UserName = request.RegisterRequest.Email;
				newUser.AvatarUrl = null;
                newUser.LockoutEnabled = lockoutEnabled;

				//Tạo Wallet "Ví tiền mặt" mặc định cho user
				var walletTypeCash = await _unitOfWork.GetRepository<WalletType>()
                    .Entities
                    .FirstOrDefaultAsync(wt => wt.Code == "CASH" 
											&& !wt.DeletedTime.HasValue, 
										cancellationToken);
                if (walletTypeCash != null)
				{
                    var wallet = new Wallet
                    {
                        Name = "Ví tiền mặt",
                        Balance = 0,
                        UserId = newUser.Id,
                        WalletTypeId = walletTypeCash.Id
                    };
					newUser.Wallets.Add(wallet);
                }

                    IdentityResult? result = await _userManager.CreateAsync(newUser, request.RegisterRequest.Password);
				if (result.Succeeded)
				{
					await _emailService.SendConfirmEmailAsync(newUser.Email!);
					await _userManager.AddToRoleAsync(newUser, RoleEnum.Member.ToString());

					// Tạo membership với gói Basic (Price = 0)
					var basicSubscription = await _unitOfWork.GetRepository<Subscription>()
						.Entities
						.FirstOrDefaultAsync(s => s.Price == 0 && s.IsActive && !s.DeletedTime.HasValue, cancellationToken);

					if (basicSubscription != null)
					{
						var membership = new Membership
						{
							UserId = newUser.Id,
							SubscriptionId = basicSubscription.Id,
							StartDate = null,
							EndDate = null,
							IsAutoRenew = false,
							Source = "System",
							IsActive = true,
							CreatedBy = "System",
							LastUpdatedBy = "System"
						};

						await _unitOfWork.GetRepository<Membership>().InsertAsync(membership);
					}
				}
				else
				{
					var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
					throw new BaseException(StatusCodes.Status400BadRequest, errors);
				}

                await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return newUser.Id.ToString();
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}

		}
	}
}
