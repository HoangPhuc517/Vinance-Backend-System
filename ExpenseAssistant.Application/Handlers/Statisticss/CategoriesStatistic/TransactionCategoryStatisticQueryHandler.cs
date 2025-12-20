namespace ExpenseAssistant.Application.Handlers.Statisticss.CategoriesStatistic
{
    public class TransactionCategoryStatisticQueryHandler
        : IRequestHandler<TransactionCategoryStatisticQuery, TransactionCategoryStatisticResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<TransactionCategoryStatisticQueryHandler> _logger;

        public TransactionCategoryStatisticQueryHandler(
            IUserContextService userContextService,
            IUnitOfWork unitOfWork,
            ILogger<TransactionCategoryStatisticQueryHandler> logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task<TransactionCategoryStatisticResponse> Handle(
            TransactionCategoryStatisticQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var param = request.TransactionCategory;

                var startUtc = DateTimeHelper.ParseToUtc(param.StartDate);
                var endUtc = DateTimeHelper.ParseToUtc(param.EndDate);

                if (startUtc is null || endUtc is null || startUtc > endUtc)
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);

                var transactionList = await _unitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(t =>
                        t.UserId == userId &&
                        !t.DeletedTime.HasValue &&
                        (param.CategoryId == null || t.CategoryId == param.CategoryId) &&
                        t.TransactionDate.Date >= startUtc.Value.Date &&
                        t.TransactionDate.Date <= endUtc.Value.Date &&
                        param.WalletId == null || t.WalletId == param.WalletId)
                    .ToListAsync(cancellationToken);

                var response = new TransactionCategoryStatisticResponse();

                if (!transactionList.Any())
                {
                    return response;
                }

                var vnOffset = TimeSpan.FromHours(7);

                IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> periods;

                if (param.PeriodType == PeriodType.Monthly)
                {
                    periods = TransactionStatisticHelper.SplitIntoMonths(
                        startUtc.Value.ToOffset(vnOffset),
                        endUtc.Value.ToOffset(vnOffset)
                    );

                    foreach (var (pStart, pEnd, index) in periods)
                    {
                        var periodTransactions = transactionList
                            .Where(t =>
                                t.TransactionDate.Date >= pStart.ToUniversalTime().Date &&
                                t.TransactionDate.Date <= pEnd.ToUniversalTime().Date
                            )
                            .ToList();

                        var total = periodTransactions.Sum(t => t.Amount);

                        response.Periods.Add(new PeriodOfTran
                        {
                            Index = index,
                            StartDate = pStart.ToUniversalTime(),
                            EndDate = pEnd.ToUniversalTime(),
                            Total = total
                        });

                        response.Total += total;
                    }
                }
                else
                {
                    periods = param.PeriodType switch
                    {
                        PeriodType.Daily => TransactionStatisticHelper.SplitIntoDays(startUtc.Value, endUtc.Value),
                        PeriodType.Weekly => TransactionStatisticHelper.SplitIntoWeeks(startUtc.Value, endUtc.Value),
                        _ => throw new BaseException(StatusCodes.Status400BadRequest, "Kiểu chu kỳ không hợp lệ.")
                    };

                    foreach (var (pStart, pEnd, index) in periods)
                    {

                        var periodTransactions = transactionList
                                                .Where(t => t.TransactionDate.Date >= pStart.Date
                                                         && t.TransactionDate.Date <= pEnd.Date)
                            .ToList();

                        var total = periodTransactions.Sum(t => t.Amount);

                        response.Periods.Add(new PeriodOfTran
                        {
                            Index = index,
                            StartDate = pStart.ToOffset(vnOffset),
                            EndDate = pEnd.ToOffset(vnOffset),
                            Total = total
                        });

                        response.Total += total;
                    }
                }

                response.Max = response.Periods.Max(p => p.Total);

                var totalPeriods = response.Periods.Count;
                response.Average = totalPeriods > 0
                    ? Math.Round(response.Total / totalPeriods, 1)
                    : 0;

                return response;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING transaction category statistics.");
                throw;
            }
        }
    }
}