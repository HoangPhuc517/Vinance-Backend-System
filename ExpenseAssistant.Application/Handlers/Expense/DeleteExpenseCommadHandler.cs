namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class DeleteExpenseCommadHandler : IRequestHandler<DeleteExpenseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteExpenseCommadHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
            catch
            {
                throw;
            }
        }
    }
}
