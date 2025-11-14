using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Application.Utils.StaticFunction;

namespace ExpenseAssistant.Application.Handlers.Statisticss.CategoriesStatistic
{
    public class OverviewStatisticQueryHandler : IRequestHandler<OverviewStatisticQuery, OverviewResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<OverviewStatisticQueryHandler> _logger;
        private readonly ICategoryUtil _categoryLookupService;

        public OverviewStatisticQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<OverviewStatisticQueryHandler> logger,
            IUserContextService userContextService,
            ICategoryUtil categoryLookupService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userContextService = userContextService;
            _categoryLookupService = categoryLookupService;
        }

        public async Task<OverviewResponse> Handle(
            OverviewStatisticQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var startDate = DateTimeHelper.ParseToUtc(request.Request.StartDate);
                var endDate = DateTimeHelper.ParseToUtc(request.Request.EndDate);

                if (startDate == null || endDate == null)
                    throw new BaseException(StatusCodes.Status400BadRequest, "Ngày bắt đầu và kết thúc không được để trống.");

                if (startDate > endDate)
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);

                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, "User is not authenticated.");

                var transactionRepo = _unitOfWork.GetRepository<Transaction>().Entities.AsNoTracking();

                var transactions = await transactionRepo
                        .Where(t =>
                            t.UserId == userId &&
                            !t.DeletedTime.HasValue &&
                            t.TransactionDate.Date >= startDate.Value.Date &&
                            t.TransactionDate.Date <= endDate.Value.Date)
                        .ToListAsync(cancellationToken);


                if (transactions.Count == 0)
                {
                    var responseNull = new OverviewResponse();
                    return responseNull;
                }


                var categoryIds = transactions.Select(t => t.CategoryId).Distinct().ToList();
                var categories = await _categoryLookupService.GetCategoriesAsync(categoryIds, userId);

                var response = new OverviewResponse();

                // Chọn loại chia theo PeriodType
                IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> periods = request.Request.PeriodType switch
                {
                    PeriodType.Daily => TransactionStatisticHelper.SplitIntoDays(startDate.Value, endDate.Value),
                    PeriodType.Weekly => TransactionStatisticHelper.SplitIntoWeeks(startDate.Value, endDate.Value),
                    PeriodType.Monthly => TransactionStatisticHelper.SplitIntoMonths(startDate.Value, endDate.Value),
                    _ => throw new BaseException(StatusCodes.Status400BadRequest, "Kiểu chu kỳ không hợp lệ.")
                };

                foreach (var (periodStart, periodEnd, index) in periods)
                {
                    var periodTransactions = transactions
                            .Where(t =>
                                t.TransactionDate.Date >= periodStart.Date &&
                                t.TransactionDate.Date <= periodEnd.Date)
                            .ToList();

                    var periodData = new Period
                    {
                        Index = index,
                        StartDate = periodStart,
                        EndDate = periodEnd,
                        Income = 0,
                        Expense = 0
                    };

                    foreach (var t in periodTransactions)
                    {
                        if (!categories.TryGetValue(t.CategoryId, out var category))
                            continue;

                        if (category.Type == CategoryType.Income.ToString())
                            periodData.Income += t.Amount;
                        else if (category.Type == CategoryType.Expense.ToString() || category.Type == CategoryType.Saving.ToString())
                            periodData.Expense += t.Amount;
                    }

                    response.Periods.Add(periodData);
                }

                response.IncomeTotal = response.Periods.Sum(p => p.Income);
                response.ExpenseTotal = response.Periods.Sum(p => p.Expense);

                response.MaxIncome = response.Periods.Max(p => p.Income);
                response.MaxExpense = response.Periods.Max(p => p.Expense);

                return response;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING overview statistics.");
                throw;
            }
        }
    }
}
