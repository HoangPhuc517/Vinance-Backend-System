namespace ExpenseAssistant.Application.Handlers.Debts
{
	public class CreateDebtCommandHandler(ILogger<CreateDebtCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IBalanceUtil balanceUtil) : IRequestHandler<CreateDebtCommand, Guid>
    {
        private ILogger<CreateDebtCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IBalanceUtil BalanceUtil => balanceUtil;

        public async Task<Guid> Handle(CreateDebtCommand request, CancellationToken cancellationToken)
        {
            var param = request.CreateDebtRequest;

            var userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
            {
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
            }

            var category = await UnitOfWork.GetRepository<DefaultCategory>().
                Entities.
                FirstOrDefaultAsync(c => c.Id == param.CategoryId && !c.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);

            var debt = new Debt
            {
                UserId = userId.Value,
                Owner = param.Owner ?? "ai đó",
                Amount = param.Amount,
                Remain = param.Amount,
                EstimateDate = param.EstimateDate?.ToUniversalTime() ?? null,
                Type = category.Type,
                IsPaid = false,
            };


            var wallet = await UnitOfWork.GetRepository<Wallet>()
                .Entities
                .Include(w => w.WalletType)
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId &&
                    w.WalletType.Code == WalletTypeCodeEnum.CASH.ToString() &&
                    !w.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCashWalletNotFound);

            var transaction = new Transaction
            {
                UserId = userId.Value,
                Note = param.Note,
                Amount = param.Amount,
                CategoryId = param.CategoryId,
                TransactionDate = param.TransactionDate.ToUniversalTime(),
                DebtId = debt.Id,
                WalletId = wallet.Id
            };

            debt.TransactionId = transaction.Id;

            var balanceAction = category.Type.GetFlowDirection() == FlowDirection.Income
                                                                    ? BalanceEnum.Plus
                                                                    : BalanceEnum.Minus;

            UnitOfWork.BeginTransaction();
            try
            {
                await BalanceUtil.AdjustBalanceForWalletAsync(wallet.Id, param.Amount, balanceAction);

                await UnitOfWork.GetRepository<Debt>().InsertAsync(debt);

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
