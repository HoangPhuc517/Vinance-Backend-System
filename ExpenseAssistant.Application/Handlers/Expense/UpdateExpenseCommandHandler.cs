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

        public UpdateExpenseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, IUserContextService userContextService, ILogger<UpdateExpenseCommandHandler> logger, IBalanceUtil balanceUtil)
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
            
            try
            {
                var userId = _userContextService.GetUserId();

                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var expense = await _unitOfWork.GetRepository<Transaction>()
                                         .Entities
                                         .FirstOrDefaultAsync(e => e.Id == request.expenseId && 
                                                                          !e.DeletedTime.HasValue,
                                                                          cancellationToken);
                if (expense == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                if (expense.UserId != userId)
                {
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);
                }

                var param = request.updateExpenseRequest;

                if (expense.Amount != param.Amount)
                {
                    var amountDiff = param.Amount - expense.Amount;

                    if (expense.EventId.HasValue)
                    {
                        var eventEntity = await _unitOfWork.GetRepository<Event>()
                                                           .Entities
                                                           .FirstOrDefaultAsync(e => e.Id == expense.EventId.Value
                                                                                  && e.UserId == userId
                                                                                  && e.Status == EventStatus.Active.ToString()
                                                                                  && !e.DeletedTime.HasValue,
                                                                               cancellationToken);
                        if (eventEntity != null)
                        {
                            eventEntity.Amount += amountDiff;
                            await _unitOfWork.GetRepository<Event>().UpdateAsync(eventEntity);
                        }
                    }
                    if (expense.SavingGoalId.HasValue)
                    {
                       var savingGoalEntity = await _unitOfWork.GetRepository<SavingGoal>()
                                                               .Entities
                                                               .FirstOrDefaultAsync(s => s.Id == expense.SavingGoalId.Value
                                                                                       && s.UserId == userId
                                                                                       && s.Status == SavingGoalStatus.Active.ToString()
                                                                                       && !s.DeletedTime.HasValue,
                                                                                    cancellationToken);

                        if (savingGoalEntity != null)
                        {
                            savingGoalEntity.AmountAvailable += amountDiff;
                            await _unitOfWork.GetRepository<SavingGoal>().UpdateAsync(savingGoalEntity);
                        }
                    }

                    var cateOfTran = await _categoryLookupService.GetCategoryAsync(expense.CategoryId);

                    var balanceAction = cateOfTran.Type.GetFlowDirection() == FlowDirection.Income
                                                                        ? BalanceEnum.Plus
                                                                        : BalanceEnum.Minus;

                    await _balanceUtil.AdjustBalanceAsync(userId.Value, amountDiff, balanceAction);
                }

                _mapper.Map(param, expense);
                expense.UpdateModifiedProperties(null, expense.UserId.ToString());

                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);
                await _unitOfWork.SaveAsync();

                return true;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING expense.");
                throw;
            }
        }
    }
}
