using ExpenseAssistant.Application.Background;

namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class DeleteExpenseCommadHandler : IRequestHandler<DeleteExpenseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteExpenseCommadHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IBalanceUtil _balanceUtil;
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public DeleteExpenseCommadHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteExpenseCommadHandler> logger,
            IUserContextService userContextService,
            ICategoryUtil categoryLookupService,
            IBalanceUtil balanceUtil,
            IBackgroundTaskQueue backgroundTaskQueue,
            IServiceScopeFactory serviceScopeFactory)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userContextService = userContextService;
            _categoryLookupService = categoryLookupService;
            _balanceUtil = balanceUtil;
            _backgroundTaskQueue = backgroundTaskQueue;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var expense = await _unitOfWork.GetRepository<Transaction>()
                                         .Entities
                                         .FirstOrDefaultAsync(_ => _.Id == request.ExpenseId &&
                                                                   !_.DeletedTime.HasValue &&
                                                                   _.UserId == userId,
                                                               cancellationToken);

                if (expense == null)
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var walletType = await _unitOfWork.GetRepository<WalletType>()
                                            .Entities
                                            .AsNoTracking()
                                            .FirstOrDefaultAsync(wt => wt.Wallets
                                                                         .Any(w => w.Id == expense.WalletId),
                                                                 cancellationToken);
                if (walletType!.Code != WalletTypeCodeEnum.CASH.ToString())
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotDeleteExpenseInNonCashWallet);
                }

                var amount = expense.Amount;

                var cate = await _categoryLookupService.GetCategoryAsync(expense.CategoryId);

                var balanceAction = cate.Type.GetFlowDirection() == FlowDirection.Income
                                    ? BalanceEnum.Minus
                                    : BalanceEnum.Plus; 

                await _balanceUtil.AdjustBalanceForWalletAsync(expense.WalletId, amount, balanceAction);

                var budgets = await _unitOfWork.GetRepository<Budget>()
                    .Entities
                    .Where(b => b.UserId == userId &&
                                b.StartDate.Date <= expense.TransactionDate.Date &&
                                b.EndDate.Date >= expense.TransactionDate.Date &&
                                !b.DeletedTime.HasValue)
                    .ToListAsync(cancellationToken);

                if (budgets != null)
                {
                    foreach (var budget in budgets)
                    {
                        budget.AmountUsed -= amount;
                    }
                }

                var debt = await _unitOfWork.GetRepository<Debt>()
                    .Entities
                    .FirstOrDefaultAsync(d => 
                        d.Id == expense.DebtId && 
                        !d.DeletedTime.HasValue, cancellationToken);

                if (debt != null)
                {
                    debt.Remain -= amount;
                }

                expense.UpdateIsDeleted(true, expense.UserId.ToString());
                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);

                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                // ===== Update forecast nếu là Expense =====
                if (cate.Type == CategoryType.Expense.ToString())
                {
                    var capturedUserId = userId.Value; // Capture variable

                    _backgroundTaskQueue.QueueBackgroundWorkItem(async token =>
                    {
                        using var scope = _serviceScopeFactory.CreateScope();
                        var forecastService = scope.ServiceProvider.GetRequiredService<IForecastService>();

                        try
                        {
                            _logger.LogInformation(
                                "Background: Updating forecast for userId: {UserId} after expense deletion",
                                capturedUserId);

                            await forecastService.UpdateForecastForUser(capturedUserId);

                            _logger.LogInformation(
                                "Background: Forecast updated successfully for userId: {UserId}",
                                capturedUserId);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "Background: Error updating forecast for userId: {UserId}",
                                capturedUserId);
                        }
                    });
                }
                return true;
            }
            catch (BaseException ex)
            {
                _unitOfWork.RollBack();
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex, "An error occurred while DELETING expense.");
                throw;
            }
        }
    }
}