namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBalanceUtil _balanceUtil;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdateExpenseCommandHandler> _logger;

        public UpdateExpenseCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICategoryUtil categoryLookupService,
            IUserContextService userContextService,
            ILogger<UpdateExpenseCommandHandler> logger,
            IBalanceUtil balanceUtil)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
            _logger = logger;
            _balanceUtil = balanceUtil;
        }

        public async Task<bool> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();

            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var expense = await _unitOfWork.GetRepository<Transaction>()
                                               .Entities
                                               .FirstOrDefaultAsync(e => e.Id == request.expenseId &&
                                                                        !e.DeletedTime.HasValue,
                                                                         cancellationToken);

                if (expense == null)
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                if (expense.UserId != userId)
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);

                var param = request.updateExpenseRequest;
                var newDate = DateTimeHelper.ParseToUtc(param.TransactionDate);
                var dateNow = DateTimeHelper.ParseToUtc(DateTime.UtcNow.Date.ToString("dd/MM/yyyy"));
                if (newDate == null || newDate.Value.Date > dateNow!.Value.Date)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDateTime);
                }

                // ------------------ HANDLE AMOUNT CHANGE ------------------
                if (expense.Amount != param.Amount || expense.TransactionDate.Date != newDate.Value.Date)
                {
                    var amountDiff = param.Amount - expense.Amount;

                    // ---- EVENT ----
                    if (expense.EventId.HasValue)
                    {
                        var eventEntity = await _unitOfWork.GetRepository<Event>()
                                                           .Entities
                                                           .FirstOrDefaultAsync(e =>
                                                                e.Id == expense.EventId.Value &&
                                                                e.UserId == userId &&
                                                                e.Status == EventStatus.Active.ToString() &&
                                                                !e.DeletedTime.HasValue,
                                                                cancellationToken);

                        if (eventEntity != null)
                        {
                            ValidateDateRange(
                                newDate,
                                expense.TransactionDate,
                                eventEntity.StartDate,
                                eventEntity.EndDate,
                                "Event",
                                eventEntity.Id
                            );

                        }
                    }

                    // ---- SAVING GOAL ----
                    if (expense.SavingGoalId.HasValue)
                    {
                        var savingGoalEntity = await _unitOfWork.GetRepository<SavingGoal>()
                                                                .Entities
                                                                .FirstOrDefaultAsync(s =>
                                                                    s.Id == expense.SavingGoalId.Value &&
                                                                    s.UserId == userId &&
                                                                    s.Status == SavingGoalStatus.Active.ToString() &&
                                                                    !s.DeletedTime.HasValue,
                                                                    cancellationToken);

                        if (savingGoalEntity != null)
                        {
                            ValidateDateRange(
                                newDate,
                                expense.TransactionDate,
                                savingGoalEntity.StartDate,
                                savingGoalEntity.EndDate,
                                "SavingGoal",
                                savingGoalEntity.Id
                            );

                            savingGoalEntity.AmountAvailable += amountDiff;
                            await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(savingGoalEntity);
                        }
                    }

                    // ---- UPDATE BALANCE ----
                    var cateOfTran = await _categoryLookupService.GetCategoryAsync(expense.CategoryId);
                    var balanceAction = cateOfTran.Type.GetFlowDirection() == FlowDirection.Income
                        ? BalanceEnum.Plus
                        : BalanceEnum.Minus;

                    await _balanceUtil.AdjustBalanceForWalletAsync(expense.WalletId, amountDiff, balanceAction);
                }

                // ------------------ UPDATE EXPENSE ------------------
                
                expense.Note = param.Note;
                expense.Amount = param.Amount;
                expense.TransactionDate = newDate!.Value;
                expense.UpdateModifiedProperties(null, expense.UserId.ToString());

                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return true;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                _unitOfWork.RollBack();
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING expense.");
                _unitOfWork.RollBack();
                throw;
            }
        }

        // -------------------- PRIVATE METHOD --------------------
        private void ValidateDateRange(
            DateTimeOffset? newDate,
            DateTimeOffset oldDate,
            DateTimeOffset startDate,
            DateTimeOffset endDate,
            string entityName,
            Guid entityId)
        {
            if (newDate!.Value.Date == oldDate.Date)
                return;

            var newDateOnly = newDate.Value.Date;
            var startDateOnly = startDate.Date;
            var endDateOnly = endDate.Date;

            if (newDateOnly < startDateOnly || newDateOnly > endDateOnly)
            {
                throw new BaseException(
                    StatusCodes.Status400BadRequest,
                    $"Ngày giao dịch phải nằm trong khoảng {DateTimeHelper.ToViDateString(startDate)} - {DateTimeHelper.ToViDateString(endDate)}, vì giao dịch thuộc {entityName}Id:{entityId}"
                );
            }
        }
    }
}
