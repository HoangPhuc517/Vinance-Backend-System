
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    internal class DeleteBudgetCommandHandler : IRequestHandler<DeleteBudgetCommand, bool>
    {
        private readonly ILogger<DeleteBudgetCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBudgetCommandHandler(ILogger<DeleteBudgetCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteBudgetCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var budget = await _unitOfWork.GetRepository<Budget>()
                                     .Entities
                                     .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue && s.UserId == userId, cancellationToken: cancellationToken);
            if (budget == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            budget.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await _unitOfWork.GetRepository<Budget>().UpdateAsync(budget);
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
    }
}
