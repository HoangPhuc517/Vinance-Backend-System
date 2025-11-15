
using ExpenseAssistant.Domain.Enums.Debt;

namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class DeleteDebtCommandHandler(ILogger<DeleteDebtCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IBalanceUtil balanceUtil) : IRequestHandler<DeleteDebtCommand, bool>
    {
        private ILogger<DeleteDebtCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IBalanceUtil BalanceUtil => balanceUtil;

        public async Task<bool> Handle(DeleteDebtCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var debt = await UnitOfWork.GetRepository<Debt>().Entities.FirstOrDefaultAsync(d => d.Id == request.Id && d.UserId == userId && !d.DeletedTime.HasValue)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var transaction = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .FirstOrDefaultAsync(t => t.Id == debt.TransactionId && t.UserId == userId && !t.DeletedTime.HasValue)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            if (debt.Amount != debt.Remain)
            {
                var transactions = debt.Transactions;

                foreach (var item in transactions)
                {
                    item.UpdateIsDeleted(true, userId.ToString());
                }
            }

            transaction.UpdateIsDeleted(true, userId.ToString());
            debt.UpdateIsDeleted(true, userId.ToString());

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
                Logger.LogError(ex, "Failed to update Debt. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
