using ExpenseAssistant.Application.Commands.SavingGoals;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Enums.Feature;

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


				if (request.goalRequest.StartDate.Date < DateTimeOffset.UtcNow.Date)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Ngày bắt đầu phải không được là ngày ở quá khứ.");
				}


				if (request.goalRequest.StartDate >= request.goalRequest.EndDate)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Ngày bắt đầu phải trước ngày kết thúc.");
				}

				var savingGoal = _mapper.Map<SavingGoal>(request.goalRequest);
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
