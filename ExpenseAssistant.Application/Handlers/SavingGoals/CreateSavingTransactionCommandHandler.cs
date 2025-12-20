using ExpenseAssistant.Application.Commands.SavingGoals;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class CreateSavingTransactionCommandHandler : IRequestHandler<CreateSavingTransactionCommand, Guid>
	{
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<CreateSavingTransactionCommandHandler> _logger;
		private readonly IBalanceUtil _balanceUtil;
		private readonly IUserContextService _userContextService;

		public CreateSavingTransactionCommandHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<CreateSavingTransactionCommandHandler> logger, IUserContextService userContextService, IBalanceUtil balanceUtil)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
			_balanceUtil = balanceUtil;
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

				var savingcate = await _unitOfWork.GetRepository<DefaultCategory>()
											.Entities
											.FirstOrDefaultAsync(s => s.Type == CategoryType.TransferSaving.ToString()) ?? throw new BaseException(StatusCodes.Status404NotFound, "Tính năng tiết kiệm không còn khả dụng.");

				if (saving.UserId != userId)
                {
					throw new BaseException(StatusCodes.Status404NotFound, "Bạn không có quyền truy cập tài nguyên này.");
				}

				var transaction = _mapper.Map<Transaction>(request.Request);
				transaction.UserId = (Guid)userId;
				transaction.SavingGoalId = saving.Id;
				transaction.CategoryId = savingcate.Id;

				var dateValid = DateTimeHelper.ParseToUtc(DateTimeOffset.UtcNow.ToString("dd/MM/yyyy"));

                transaction.TransactionDate = dateValid!.Value;
				await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

				await _balanceUtil.AdjustBalanceAsync(userId.Value, transaction.Amount, BalanceEnum.Minus);

				saving.AmountAvailable += transaction.Amount;
				if (saving.AmountAvailable >= saving.TargetAmount)
				{
					saving.Status = SavingGoalStatus.Completed.ToString();
				}
				await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(saving);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return transaction.Id;
			}
			catch
			{
				_unitOfWork.RollBack();
				_logger.LogError("CreateSavingGoalTran: An error occurred while creating saving goal transaction for user.");
				throw;
			}
		}
	}
}
