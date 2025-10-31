using ExpenseAssistant.Application.Queries.Budget;

namespace ExpenseAssistant.Application.Handlers.Budgets
{
    public class BudgetDetailQueryHandler(ILogger<BudgetDetailQueryHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<BudgetDetailQuery, GetBudgetDetailResponse>
    {
        private ILogger<BudgetDetailQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IMapper Mapper => mapper;

        public async Task<GetBudgetDetailResponse> Handle(BudgetDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = UserContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                // Check budget exists
                var budget = await UnitOfWork.GetRepository<Budget>()
                    .Entities
                    .Where(s =>
                        s.Id == request.Id &&
                        s.UserId == userId &&
                        !s.DeletedTime.HasValue)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var result = Mapper.Map<GetBudgetDetailResponse>(budget);

                result.DailyExpenses = await UnitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(s =>
                        s.UserId == budget.UserId &&
                        s.CategoryId == budget.CategoryId &&
                        s.TransactionDate >= budget.StartDate &&
                        s.TransactionDate <= budget.EndDate)
                    .Select(s => new DailyExpenseDto
                    {
                        TransactionDate = s.TransactionDate,
                        Amount = s.Amount,
                    })
                    .ToListAsync(cancellationToken);

                var today = DateTimeOffset.UtcNow;
                var estimateDate = budget.EndDate < today ? budget.EndDate : today;

                var totalDays = (decimal)(budget.EndDate - budget.StartDate).TotalDays;
                var elapsedDays = (decimal)(estimateDate - budget.StartDate).TotalDays;
                var remainingDays = (decimal)(budget.EndDate - today).TotalDays;

                // Tránh chia với 0
                if (totalDays <= 0) totalDays = 1;
                if (elapsedDays <= 0) elapsedDays = 1;
                if (remainingDays < 0) remainingDays = 0;

                var remainingBudget = budget.Amount - budget.AmountUsed;

                // Tính estimate chi tiêu
                var isNotStarted = today < budget.StartDate;
                var isEnded = today > budget.EndDate;

                result.ExpectedTotalSpending = budget.Amount / totalDays;

                if (isEnded)
                {
                    result.ActualAverageDailySpending = budget.AmountUsed / totalDays;
                    result.RecommendedDailySpending = 0;
                }
                else if (isNotStarted)
                {
                    result.ActualAverageDailySpending = 0;
                    result.RecommendedDailySpending = budget.Amount / totalDays;
                }
                else
                {
                    result.ActualAverageDailySpending = budget.AmountUsed / elapsedDays;
                    result.RecommendedDailySpending = remainingBudget / remainingDays;
                }

                var defaultCat = await UnitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .Where(s => s.Id == budget.CategoryId)
                    .Select(s => new { s.Name, s.Icon })
                    .FirstOrDefaultAsync(cancellationToken);

                if (defaultCat != null)
                {
                    result.CategoryName = defaultCat.Name ?? "Không xác định";
                    result.CategoryIcon = defaultCat.Icon ?? "❓";
                }
                else
                {
                    var personalCat = await UnitOfWork.GetRepository<PersonalCategory>()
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
                Logger.LogError(ex, "Failed to get BudgetDetail. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
