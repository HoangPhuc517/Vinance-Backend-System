namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class DebtDetailQueryHandler(
        IUnitOfWork unitOfWork,
        IUserContextService userContextService
    ) : IRequestHandler<DebtDetailQuery, GetDebtDetailResponse>
    {
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<GetDebtDetailResponse> Handle(DebtDetailQuery request, CancellationToken cancellationToken)
        {
            var userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var debt = await UnitOfWork.GetRepository<Debt>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.Id == request.Id &&
                    s.UserId == userId &&
                    !s.DeletedTime.HasValue,
                    cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);
 
            var transactionId = request.TransactionId ?? debt.TransactionId;

            var transaction = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .FirstOrDefaultAsync(t =>
                    t.DebtId == debt.Id &&
                    t.Id == transactionId &&
                    !t.DeletedTime.HasValue,
                    cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var category = await UnitOfWork.GetRepository<DefaultCategory>()
                .Entities
                .Where(c => c.Id == transaction.CategoryId && !c.DeletedTime.HasValue)
                .Select(c => new { c.Id, c.Name, c.Type, c.Icon })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);

            var response = new GetDebtDetailResponse
            {
                Id = debt.Id,
                Owner = debt.Owner,
                Amount = transaction.Amount,
                Remain = debt.Remain,
                EstimateDate = debt.EstimateDate,
                Type = debt.Type,
                IsPaid = debt.IsPaid,

                TransactionDate = transaction.TransactionDate,
                Note = transaction.Note,

                Category = new CategoryInfo
                {
                    Id = category.Id,
                    Name = category.Name,
                    Type = category.Type,
                    Icon = category.Icon
                }
            };

            bool isRootTransaction = transactionId == debt.TransactionId;

            if (!isRootTransaction)
            {
                response.Type = category.Type;     
                response.Remain = null;
                response.EstimateDate = null;
                response.IsPaid = null;
            }

            return response;
        }
    }
}
