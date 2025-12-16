
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class DeleteBudgetCommandHandler(ILogger<DeleteBudgetCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<DeleteBudgetCommand, bool>
    {
        private ILogger<DeleteBudgetCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(DeleteBudgetCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var budget = await UnitOfWork.GetRepository<Budget>()
                                     .Entities
                                     .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue && s.UserId == userId, cancellationToken: cancellationToken)
                         ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            budget.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await UnitOfWork.GetRepository<Budget>().UpdateAsync(budget);
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to delete Budget. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
