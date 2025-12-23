namespace ExpenseAssistant.Application.Handlers.Debts
{
	public class CreateDebtTransactionCommandHandler(ILogger<CreateDebtTransactionCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IBalanceUtil balanceUtil) : IRequestHandler<CreateDebtTransactionCommand, Guid>
    {
        private ILogger<CreateDebtTransactionCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IBalanceUtil BalanceUtil => balanceUtil;

        public async Task<Guid> Handle(CreateDebtTransactionCommand request, CancellationToken cancellationToken)
        {
            var param = request.CreateDebtTransactionRequest;

            var userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
            {
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
            }

            var category = await UnitOfWork.GetRepository<DefaultCategory>().
                Entities.
                FirstOrDefaultAsync(c => c.Id == param.CategoryId && !c.DeletedTime.HasValue && (c.Type == CategoryType.DebtCollection.ToString() || c.Type == CategoryType.Repay.ToString()), cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);

            if (param.DebtId != null)
            {
                var debt = await UnitOfWork.GetRepository<Debt>().
                    Entities.
                    FirstOrDefaultAsync(d => d.Id == param.DebtId && d.UserId == userId && !d.DeletedTime.HasValue, cancellationToken)
                    ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

                debt.Remain -= param.Amount;

                if (debt.Remain == 0)
                {
                    debt.IsPaid = true;
                }
            }

            var balanceAction = category.Type.GetFlowDirection() == FlowDirection.Income
                                                                    ? BalanceEnum.Plus
                                                                    : BalanceEnum.Minus;

            var transaction = new Transaction
            {
                UserId = userId.Value,
                Note = param.Note,
                Amount = param.Amount,
                CategoryId = param.CategoryId,
                TransactionDate = param.TransactionDate.ToUniversalTime(),
                DebtId = param.DebtId,
            };

            var wallet = await UnitOfWork.GetRepository<Wallet>()
                .Entities
                .FirstOrDefaultAsync(w => 
                    w.WalletType.Code == WalletTypeCodeEnum.CASH.ToString() && 
                    w.UserId == userId && 
                    !w.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCashWalletNotFound);
            transaction.WalletId = wallet.Id;
            UnitOfWork.BeginTransaction();
            try
            {
                await BalanceUtil.AdjustBalanceForWalletAsync(wallet.Id, param.Amount, balanceAction);

                await UnitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

                await UnitOfWork.SaveAsync();

                UnitOfWork.CommitTransaction();

                return transaction.Id;
            }
            catch (Exception ex)
            {
                UnitOfWork.RollBack();
                Logger.LogError(ex, "An error occurred while CREATTING expense.");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.INTERNAL_SERVER_ERROR);
            }
        }
    }
}
