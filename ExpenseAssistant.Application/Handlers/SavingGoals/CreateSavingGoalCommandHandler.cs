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

				var hasBankAccount = await _unitOfWork.GetRepository<Bank>()
											.Entities
											.AnyAsync(b => b.UserId == userId);

				if (!hasBankAccount)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Vui lòng liên kết tài khoản ngân hàng.");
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

				if (request.goalRequest.StartDate.Date > DateTimeOffset.UtcNow.Date)
				{
					savingGoal.Status = SavingGoalStatus.NotStarted.ToString();
				}

				savingGoal.UserId = (Guid)userId;

				await _unitOfWork.GetRepository<SavingGoal>().InsertAsync(savingGoal);
				await _unitOfWork.SaveAsync();

				// Tăng usage count sau khi tạo thành công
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
