namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class DeleteExpenseCommadHandler : IRequestHandler<DeleteExpenseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteExpenseCommadHandler> _logger;

        public DeleteExpenseCommadHandler(IUnitOfWork unitOfWork, ILogger<DeleteExpenseCommadHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var expense = await _unitOfWork.GetRepository<Transaction>()
                                         .Entities
                                         .FirstOrDefaultAsync(_ => _.Id == request.ExpenseId && 
                                                                        !_.DeletedTime.HasValue,
                                                                        cancellationToken);
                if (expense == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                expense.UpdateIsDeleted(true, expense.UserId.ToString());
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
                _logger.LogError(ex, "An error occurred while DELETING expense.");
                throw;
            }
        }
    }
}
