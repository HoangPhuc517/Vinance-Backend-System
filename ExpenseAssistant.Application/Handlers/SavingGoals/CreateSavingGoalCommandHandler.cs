using ExpenseAssistant.Application.Commands.SavingGoals;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class CreateSavingGoalCommandHandler : IRequestHandler<CreateSavingGoalCommand, Guid>
	{

		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<CreateSavingGoalCommandHandler> _logger;
		private readonly IUserContextService _userContextService;
		private readonly IFeaturePermissionUtil _featurePermissionUtil;

		public CreateSavingGoalCommandHandler(
			IMapper mapper,
			IUnitOfWork unitOfWork,
			ILogger<CreateSavingGoalCommandHandler> logger,
			IUserContextService userContextService,
			IFeaturePermissionUtil featurePermissionUtil)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
			_featurePermissionUtil = featurePermissionUtil;
		}

		public async Task<Guid> Handle(CreateSavingGoalCommand request, CancellationToken cancellationToken)
		{
			try
			{
				_unitOfWork.BeginTransaction();

				var userId = _userContextService.GetUserId();

				var isUseWallet = await _unitOfWork.GetRepository<SavingGoal>()
													.Entities
													.AnyAsync(g => g.UserId == userId && g.Status == SavingGoalStatus.Active.ToString() && g.WalletId == request.goalRequest.WalletId);

				if (isUseWallet) {
					throw new BaseException(StatusCodes.Status403Forbidden, "Ví đã được sử dụng.");
				}

				var type = await _unitOfWork.GetRepository<SavingType>()
											.Entities
											.FirstOrDefaultAsync(t => t.Id == request.goalRequest.SavingTypeId) ?? throw new BaseException(StatusCodes.Status404NotFound, "Loại tiết kiệm không khả dụng.");

				var isUsedType = await _unitOfWork.GetRepository<SavingGoal>()
													.Entities
													.AnyAsync(t =>
														t.SavingTypeId == request.goalRequest.SavingTypeId &&
														t.UserId == userId &&
														(t.Status == SavingGoalStatus.Active.ToString() ||
														 t.Status == SavingGoalStatus.NotStarted.ToString() ||
														 t.Status == SavingGoalStatus.Paused.ToString())
													);

				if (isUsedType)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Loại tiết kiệm đã được sử dụng cho mục tiêu khác.");
				}


			var savingGoal = _mapper.Map<SavingGoal>(request.goalRequest);

				var dateNow = DateTimeOffset.UtcNow;
				var dateNowNew = new DateTimeOffset(dateNow.Year, dateNow.Month, dateNow.Day, 0, 0, 0, TimeSpan.Zero);
				var dateNowPasre = DateTimeHelper.ParseToUtc(dateNowNew.ToString("dd/MM/yyyy"));
				var startdate = DateTimeHelper.ParseToUtc(request.goalRequest.StartDate.ToString("dd/MM/yyyy"))!.Value;

				DateTime utcNow = DateTime.UtcNow;

                TimeZoneInfo vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

                DateTime vnNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, vnTimeZone);

                DateTime todayVn = vnNow.Date;

                var startdateV = TimeZoneInfo.ConvertTime(request.goalRequest.StartDate, vnTimeZone).Date;

                if (startdateV > todayVn)
				{
					savingGoal.Status = SavingGoalStatus.NotStarted.ToString();
				}

				savingGoal.UserId = userId!.Value;
				savingGoal.StartDate = startdate;

				var endDate = DateTimeHelper.ParseToUtc(request.goalRequest.EndDate.ToString("dd/MM/yyyy"));
				savingGoal.EndDate = endDate!.Value;

				await _unitOfWork.GetRepository<SavingGoal>().InsertAsync(savingGoal);
				await _unitOfWork.SaveAsync();

				await _featurePermissionUtil.IncrementFeatureUsageAsync(userId.Value, FeatureType.SavingsGoalLimit);

				_unitOfWork.CommitTransaction();

				return savingGoal.Id;
			}
			catch
			{
				_unitOfWork.RollBack();
				_logger.LogError("CreateSavingGoal: An error occurred while creating saving goal for user.");
				throw;
			}
		}
	}
}
