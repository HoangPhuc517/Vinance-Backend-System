namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class DebtDetailQueryHandler(IUnitOfWork unitOfWork, IUserContextService userContextService) : IRequestHandler<DebtDetailQuery, GetDebtDetailResponse>
    {
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<GetDebtDetailResponse> Handle(DebtDetailQuery request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var debt = await UnitOfWork.GetRepository<Debt>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.Id == request.Id &&
                    !s.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var transaction = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .FirstOrDefaultAsync(t =>
                    t.DebtId == debt.Id &&
                    t.Id == debt.TransactionId &&
                    !t.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var category = await UnitOfWork.GetRepository<DefaultCategory>()
                .Entities
                .FirstOrDefaultAsync(c =>
                    c.Id == transaction.CategoryId &&
                    !c.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);

            var response = new GetDebtDetailResponse
            {
                Id = debt.Id,
                Owner = debt.Owner,
                Amount = debt.Amount,
                Remain = debt.Remain,
                EstimateDate = debt.EstimateDate,
                Type = debt.Type,
                IsPaid = debt.IsPaid,
                Note = transaction.Note,
                TransactionDate = transaction.TransactionDate,
                Category = new CategoryInfo
                {
                    Id = category.Id,
                    Name = category.Name,
                    Type = category.Type,
                    Icon = category.Icon,
                }
            };

            return response;
        }
    }
}
