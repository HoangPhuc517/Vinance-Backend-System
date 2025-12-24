namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class UpdateDebtCommandHandler(ILogger<UpdateDebtCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IBalanceUtil balanceUtil) : IRequestHandler<UpdateDebtCommand, bool>
    {
        private ILogger<UpdateDebtCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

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

            if (updateRequest.EstimateDate != null)
            {
                debt.EstimateDate = updateRequest.EstimateDate.Value.ToUniversalTime();
            }

            if (updateRequest.Owner != null)
            {
                debt.Owner = updateRequest.Owner;
            }

            transaction.Note = updateRequest.Note;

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
