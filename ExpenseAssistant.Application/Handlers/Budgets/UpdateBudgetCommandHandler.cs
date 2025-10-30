
using ExpenseAssistant.Application.Utils.Interface;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class UpdateBudgetCommandHandler : IRequestHandler<UpdateBudgetCommand, GetBudgetDetailResponse>
    {
        private readonly ILogger<UpdateBudgetCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBudgetUtil _budgetService;

        public UpdateBudgetCommandHandler(ILogger<UpdateBudgetCommandHandler> logger, IUserContextService userContextService, IMapper mapper, IUnitOfWork unitOfWork, IBudgetUtil budgetService)
        {
            _logger = logger;
            _userContextService = userContextService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _budgetService = budgetService;
        }

        public async Task<GetBudgetDetailResponse> Handle(UpdateBudgetCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateBudgetRequest = request.UpdateBudgetRequest;

            var budget = await _unitOfWork.GetRepository<Budget>()
                .Entities
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Id == request.Id, cancellationToken: cancellationToken);

            if (budget == null) 
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            var existingBudget = await _unitOfWork.GetRepository<Budget>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.CategoryId == updateBudgetRequest.CategoryId &&
                    s.StartDate == updateBudgetRequest.StartDate &&
                    s.EndDate == updateBudgetRequest.EndDate, cancellationToken: cancellationToken);

            if (existingBudget != null)
                throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageConflictBudgetInfor);

            budget.Note = updateBudgetRequest.Note;
            budget.Amount = updateBudgetRequest.Amount;
            budget.StartDate = new DateTimeOffset(
                updateBudgetRequest.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();
            budget.EndDate = new DateTimeOffset(
                updateBudgetRequest.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();
            budget.AmountUsed = await _budgetService.CalculateAmountUsed(budget);
            budget.UpdateModifiedProperties(null, userId.ToString());
            try
            {
                await _unitOfWork.SaveAsync();

                var result = await _budgetService.GetBudgetDetail(budget, cancellationToken);

                var defaultCat = await _unitOfWork.GetRepository<DefaultCategory>()
                .Entities
                .Where(s => s.Id == budget.CategoryId)
                .Select(s => new { s.Name, s.Icon })
                .FirstOrDefaultAsync(cancellationToken);

                if (defaultCat != null)
                {
                    result.CategoryName = defaultCat.Name;
                    result.CategoryIcon = defaultCat.Icon;
                }
                else
                {
                    var personalCat = await _unitOfWork.GetRepository<PersonalCategory>()
                        .Entities
                        .Where(s => s.Id == budget.CategoryId && s.UserId == userId)
                        .Select(s => new { s.Name, s.Icon })
                        .FirstOrDefaultAsync(cancellationToken);

                    result.CategoryName = personalCat?.Name ?? "Không xác định";
                    result.CategoryIcon = personalCat?.Icon ?? "❓";
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update budget for user {CategoryType}", userId);
                throw;
            }
        }
    }
}
