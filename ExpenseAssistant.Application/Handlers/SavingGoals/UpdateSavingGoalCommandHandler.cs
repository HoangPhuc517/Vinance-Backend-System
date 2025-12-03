using ExpenseAssistant.Application.Commands.SavingGoals;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class UpdateSavingGoalCommandHandler : IRequestHandler<UpdateSavingGoalCommand, Unit>
	{

		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<UpdateSavingGoalCommandHandler> _logger;
		private readonly IUserContextService _userContextService;

		public UpdateSavingGoalCommandHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<UpdateSavingGoalCommandHandler> logger, IUserContextService userContextService)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
		}

		public async Task<Unit> Handle(UpdateSavingGoalCommand request, CancellationToken cancellationToken)
		{
			try
			{
				_unitOfWork.BeginTransaction();

				var userId = _userContextService.GetUserId();

				var saving = await _unitOfWork.GetRepository<SavingGoal>()
												.Entities
												.FirstOrDefaultAsync(s => s.Id == request.Id && s.UserId == userId) ?? throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy mục tiết kiệm của bạn");

				if (request.UpdateSaving.SavingTypeId.HasValue && request.UpdateSaving.SavingTypeId != saving.SavingTypeId)
				{
					var type = await _unitOfWork.GetRepository<SavingType>()
												.Entities
												.FirstOrDefaultAsync(t => t.Id == request.UpdateSaving.SavingTypeId.Value) ?? throw new BaseException(StatusCodes.Status404NotFound, "Loại tiết kiệm không khả dụng");

					var isUsedType = await _unitOfWork.GetRepository<SavingGoal>()
													.Entities
													.AnyAsync(t =>
														t.SavingTypeId == request.UpdateSaving.SavingTypeId &&
														t.UserId == userId &&
														(t.Status == SavingGoalStatus.Active.ToString() ||
														 t.Status == SavingGoalStatus.NotStarted.ToString() ||
														 t.Status == SavingGoalStatus.Paused.ToString())
													);

					if (isUsedType)
					{
						throw new BaseException(StatusCodes.Status400BadRequest, "Loại tiết kiệm đã được sử dụng cho mục tiêu khác.");
					}
				}
				
				_mapper.Map(request.UpdateSaving, saving);
				saving.UpdateModifiedProperties(null, userId.ToString());

				await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(saving);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();
				_logger.LogInformation("User {CategoryType} updated saving goal {SavingGoalId}", userId, saving.Id);
				return Unit.Value;
			}
			catch
			{
				_unitOfWork.RollBack();
				_logger.LogError("UpdateSavingGoal: An error occurred while update saving goal.");
				throw;
			}
		}
	}
}
