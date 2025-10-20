using ExpenseAssistant.Application.Commands.SavingGoals;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class CreateSavingTransactionCommandHandler : IRequestHandler<CreateSavingTransactionCommand, Guid>
	{
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<CreateSavingTransactionCommandHandler> _logger;
		private readonly IUserContextService _userContextService;

		public CreateSavingTransactionCommandHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<CreateSavingTransactionCommandHandler> logger, IUserContextService userContextService)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
		}

		public async Task<Guid> Handle(CreateSavingTransactionCommand request, CancellationToken cancellationToken)
		{
			try
			{
				_unitOfWork.BeginTransaction();

				var userId = _userContextService.GetUserId();

				var saving = await _unitOfWork.GetRepository<SavingGoal>()
												.Entities
												.FirstOrDefaultAsync(s => s.Id == request.SavingGoalId) ?? throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy mục tiết kiệm của bạn");

                if (saving.UserId != userId)
                {
					throw new BaseException(StatusCodes.Status404NotFound, "Bạn không có quyền truy cập tài nguyên này.");
				}

				var transaction = _mapper.Map<Transaction>(request.Request);
				transaction.UserId = (Guid)userId;
				transaction.SavingGoalId = saving.Id;
				await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

				saving.AmountAvailable += transaction.Amount;
				await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(saving);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return transaction.Id;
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
