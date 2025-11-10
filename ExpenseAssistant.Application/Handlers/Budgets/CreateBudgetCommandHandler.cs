using ExpenseAssistant.Domain.Enums.Budget;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class CreateBudgetCommandHandler(ILogger<CreateBudgetCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateBudgetCommand, Guid>
    {
        private ILogger<CreateBudgetCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<Guid> Handle(CreateBudgetCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var budget = Mapper.Map<Budget>(request.CreateBudgetRequest);

            budget.StartDate = new DateTimeOffset(
                budget.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();

            budget.EndDate = new DateTimeOffset(
                budget.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();


            var today = DateTimeOffset.UtcNow.Date;

            if (budget.StartDate > today)
            {
                budget.Status = AdvertiseStatus.NotStarted.ToString();
            }

            budget.UserId = userId.Value;

            var existingBudget = await UnitOfWork.GetRepository<Budget>()
                .Entities
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.CategoryId == budget.CategoryId &&
                    s.StartDate == budget.StartDate &&
                    s.EndDate == budget.EndDate, cancellationToken: cancellationToken);

            if (existingBudget != null && !request.ForceReplace)
                throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageConflictBudgetInfor);

            try
            {
                if (existingBudget != null && request.ForceReplace)
                {
                    existingBudget.Amount = budget.Amount;
                    existingBudget.AmountUsed = await UnitOfWork.GetRepository<Transaction>()
                        .Entities
                        .AsNoTracking()
                        .Where(s =>
                            s.UserId == budget.UserId &&
                            s.CategoryId == budget.CategoryId &&
                            s.TransactionDate >= budget.StartDate &&
                            s.TransactionDate <= budget.EndDate)
                        .SumAsync(s => s.Amount, cancellationToken: cancellationToken);
                    existingBudget.UpdateModifiedProperties(null, userId.ToString());

                    await UnitOfWork.GetRepository<Budget>().UpdateAsync(existingBudget);
                    await UnitOfWork.SaveAsync();
                }
                else
                {
                    await UnitOfWork.GetRepository<Budget>().InsertAsync(budget);
                    await UnitOfWork.SaveAsync();
                }

                return budget.Id;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to create Budget. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
