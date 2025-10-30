using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Enums.Budget;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class CreateBudgetCommandHandler : IRequestHandler<CreateBudgetCommand, Guid>
    {
        private readonly ILogger<CreateBudgetCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBudgetUtil _budgetService;

        public CreateBudgetCommandHandler(ILogger<CreateBudgetCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper, IBudgetUtil budgetService)
        {
            _logger = logger;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _budgetService = budgetService;
        }

        public async Task<Guid> Handle(CreateBudgetCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var budget = _mapper.Map<Budget>(request.CreateBudgetRequest);

            budget.StartDate = new DateTimeOffset(
                budget.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();

            budget.EndDate = new DateTimeOffset(
                budget.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();


            var today = DateTimeOffset.UtcNow.Date;

            if (budget.StartDate > today)
            {
                budget.Status = BudgetStatus.NotStarted.ToString();
            }

            budget.UserId = userId.Value;

            var existingBudget = await _unitOfWork.GetRepository<Budget>()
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
                    existingBudget.AmountUsed = await _budgetService.CalculateAmountUsed(budget);
                    existingBudget.UpdateModifiedProperties(null, userId.ToString());

                    await _unitOfWork.GetRepository<Budget>().UpdateAsync(existingBudget);
                    await _unitOfWork.SaveAsync();
                }
                else
                {
                    await _unitOfWork.GetRepository<Budget>().InsertAsync(budget);
                    await _unitOfWork.SaveAsync();
                }

                return budget.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create budget for user {CategoryType}", userId);
                throw;
            }
        }
    }
}
