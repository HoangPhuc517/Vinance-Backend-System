using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Application.Utils.StaticFunction;
using ExpenseAssistant.Infrastructure.Services;
using MediatR;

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

                if (request.Request.StartDate == default || request.Request.EndDate == default)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest,
                        ErrorMessages.ErrorMessageInvalidDateRange);
                }

                var userId = _userContextService.GetUserId();
                if (userId == null)
                    throw new BaseException(StatusCodes.Status401Unauthorized, "User is not authenticated.");

                var transactionRepo = _unitOfWork.GetRepository<Transaction>().Entities.AsNoTracking();

                var transactions = await transactionRepo
                                  .Where(t =>
                                      t.UserId == userId &&
                                      !t.DeletedTime.HasValue &&
                                      t.CategoryId.HasValue &&
                                      (startDate == null || t.TransactionDate.Value.Date >= startDate.Value.Date) &&
                                      (endDate == null || t.TransactionDate.Value.Date <= endDate.Value.Date)
                                  )
                                  .ToListAsync(cancellationToken);


                if (transactions.Count == 0)
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var categoryIds = transactions.Select(t => t.CategoryId!.Value).Distinct().ToList();
                var categories = await _categoryLookupService.GetCategoriesAsync(categoryIds, userId);

                var response = new OverviewResponse();

                // --- Chia dữ liệu theo tuần ---
                var weeks = SplitIntoWeeks(startDate.Value, endDate.Value);
                foreach (var (weekStart, weekEnd, index) in weeks)
                {
                    var weekTransactions = transactions
                        .Where(t => t.TransactionDate >= weekStart && t.TransactionDate <= weekEnd)
                        .ToList();

                    var dataOfWeek = new DataOfWeek
                    {
                        Index = index,
                        StartDate = weekStart,
                        EndDate = weekEnd,
                        Income = 0,
                        Expense = 0
                    };

                    foreach (var t in weekTransactions)
                    {
                        if (!categories.TryGetValue(t.CategoryId!.Value, out var category)) continue;

                        if (category.Type == CategoryType.Income.ToString())
                            dataOfWeek.Income += t.Amount;
                        else
                            dataOfWeek.Expense += t.Amount;
                    }

                    response.DataOfWeeks.Add(dataOfWeek);
                    response.IncomeTotal += dataOfWeek.Income;
                    response.ExpenseTotal += dataOfWeek.Expense;
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OverviewStatisticQueryHandler: {Message}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Chia một khoảng thời gian thành các tuần (7 ngày mỗi tuần).
        /// Tuần cuối có thể nhỏ hơn 7 ngày.
        /// </summary>
        private static IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> SplitIntoWeeks(DateTimeOffset start, DateTimeOffset end)
        {
            var index = 0;
            var currentStart = start;

            while (currentStart <= end)
            {
                var currentEnd = currentStart.AddDays(6);
                if (currentEnd > end)
                    currentEnd = end;

                yield return (currentStart, currentEnd, index);
                index++;
                currentStart = currentEnd.AddDays(1);
            }
        }
    }
}
