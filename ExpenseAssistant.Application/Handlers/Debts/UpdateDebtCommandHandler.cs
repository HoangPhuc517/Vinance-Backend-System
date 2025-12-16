namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class UpdateDebtCommandHandler(ILogger<UpdateDebtCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IBalanceUtil balanceUtil) : IRequestHandler<UpdateDebtCommand, bool>
    {
        private ILogger<UpdateDebtCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IBalanceUtil BalanceUtil => balanceUtil;

        public async Task<bool> Handle(UpdateDebtCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateRequest = request.UpdateDebtRequest;

            var debtRepo = UnitOfWork.GetRepository<Debt>();
            var debt = await debtRepo.Entities.FirstOrDefaultAsync(d => d.Id == request.Id && d.UserId == userId && !d.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var transaction = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .FirstOrDefaultAsync(t => t.Id == debt.TransactionId && t.UserId == userId && !t.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var alreadyPaid = debt.Amount - debt.Remain;

            if (updateRequest.Amount != transaction.Amount)
            {
                if (updateRequest.Amount < alreadyPaid)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageUpdateDebtAmount);
                }
                else if (updateRequest.Amount == alreadyPaid)
                {
                    debt.Remain = 0;
                    debt.IsPaid = true;
                }
                else if (updateRequest.Amount > alreadyPaid && debt.IsPaid)
                {
                    debt.Remain = updateRequest.Amount - alreadyPaid;
                    debt.IsPaid = false;
                }

                if (updateRequest.Amount < transaction.Amount)
                {
                    await BalanceUtil.AdjustBalanceForWalletAsync(transaction.WalletId, transaction.Amount - updateRequest.Amount, BalanceEnum.Plus);
                }
                else
                {
                    await BalanceUtil.AdjustBalanceForWalletAsync(transaction.WalletId, updateRequest.Amount - transaction.Amount, BalanceEnum.Minus);
                }
            }

            debt.Amount = updateRequest.Amount;
            if (updateRequest.EstimateDate != null)
            {
                debt.EstimateDate = updateRequest.EstimateDate.Value.ToUniversalTime();
            }

            transaction.TransactionDate = updateRequest.TransactionDate.ToUniversalTime();
            transaction.Note = updateRequest.Note;
            transaction.Amount = updateRequest.Amount;

            UnitOfWork.BeginTransaction();
            try
            {
                await UnitOfWork.SaveAsync();
                UnitOfWork.CommitTransaction();

                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.RollBack();
                Logger.LogError(ex, "Failed to update Debt. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
