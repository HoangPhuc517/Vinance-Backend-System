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

				if (request.UpdateSaving.SavingTypeId.HasValue)
				{
					var type = await _unitOfWork.GetRepository<SavingType>()
												.Entities
												.FirstOrDefaultAsync(t => t.Id == request.UpdateSaving.SavingTypeId.Value) ?? throw new BaseException(StatusCodes.Status404NotFound, "Loại tiết kiệm không khả dụng");
				}

				if (request.UpdateSaving.StartDate.HasValue)
				{
					if (request.UpdateSaving.StartDate.Value.Date < DateTimeOffset.UtcNow.Date)
						throw new BaseException(StatusCodes.Status400BadRequest, "Ngày bắt đầu không được là ngày ở quá khứ.");

					if(request.UpdateSaving.EndDate == null && request.UpdateSaving.StartDate.Value.Date >= saving.EndDate)
					{
						throw new BaseException(StatusCodes.Status400BadRequest, "Ngày bắt đầu đang trễ hơn ngày kết thúc trước đó.");
					}
				}

				if (request.UpdateSaving.EndDate.HasValue)
				{
					if (request.UpdateSaving.EndDate.Value.Date < DateTimeOffset.UtcNow.Date)
						throw new BaseException(StatusCodes.Status400BadRequest, "Ngày kết thúc không được là ngày ở quá khứ.");

					if (request.UpdateSaving.StartDate == null && request.UpdateSaving.EndDate.Value.Date >= saving.StartDate)
					{
						throw new BaseException(StatusCodes.Status400BadRequest, "Ngày kết thúc đang sớm hơn ngày bắt đầu trước đó.");
					}
				}

				if (request.UpdateSaving.StartDate.HasValue && request.UpdateSaving.EndDate.HasValue &&
					request.UpdateSaving.StartDate.Value >= request.UpdateSaving.EndDate.Value)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Ngày bắt đầu phải trước ngày kết thúc.");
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
