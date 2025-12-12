namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class UpdateBudgetCommandHandler(ILogger<UpdateBudgetCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<UpdateBudgetCommand, bool>
    {
        private ILogger<UpdateBudgetCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(UpdateBudgetCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateBudgetRequest = request.UpdateBudgetRequest;

            // Check if budget exists
            var budget = await UnitOfWork.GetRepository<Budget>().Entities
                .FirstOrDefaultAsync(s => 
                                    s.UserId == userId && 
                                    s.Id == request.Id, 
                                    cancellationToken: cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            var existingBudget = await UnitOfWork.GetRepository<Budget>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.CategoryId == updateBudgetRequest.CategoryId &&
                    s.StartDate == updateBudgetRequest.StartDate.ToUniversalTime() &&
                    s.EndDate == updateBudgetRequest.EndDate.ToUniversalTime(), cancellationToken: cancellationToken);

            if (existingBudget != null)
                throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageConflictBudgetInfor);

            // Update budget properties
            budget.Note = updateBudgetRequest.Note;
            budget.CategoryId = updateBudgetRequest.CategoryId;
            budget.Amount = updateBudgetRequest.Amount;
            budget.StartDate = new DateTimeOffset(updateBudgetRequest.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();
            budget.EndDate = new DateTimeOffset(updateBudgetRequest.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();
            budget.AmountUsed = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .AsNoTracking()
                .Where(s =>
                    s.UserId == budget.UserId &&
                    s.CategoryId == budget.CategoryId &&
                    s.TransactionDate >= budget.StartDate &&
                    s.TransactionDate <= budget.EndDate &&
                    !s.DeletedTime.HasValue)
                .SumAsync(s => s.Amount, cancellationToken: cancellationToken);

            budget.UpdateModifiedProperties(null, userId.ToString());
            try
            {
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to update Budget. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
