using ExpenseAssistant.Application.Utils.StaticFunction;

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
                        t.TransactionDate >= startUtc.Value &&
                        t.TransactionDate <= endUtc.Value)
                    .ToListAsync(cancellationToken);

                if (!transactionList.Any())
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var response = new TransactionCategoryStatisticResponse();


                // Chọn loại chia theo PeriodType
                IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> periods = request.TransactionCategory.PeriodType switch
                {
                    PeriodType.Daily => TransactionStatisticHelper.SplitIntoDays(startUtc.Value, endUtc.Value),
                    PeriodType.Weekly => TransactionStatisticHelper.SplitIntoWeeks(startUtc.Value, endUtc.Value),
                    PeriodType.Monthly => TransactionStatisticHelper.SplitIntoMonths(startUtc.Value, endUtc.Value),
                    _ => throw new BaseException(StatusCodes.Status400BadRequest, "Kiểu chu kỳ không hợp lệ.")
                };

                var vnOffset = TimeSpan.FromHours(7);

                
                foreach (var (pStart, pEnd, index) in periods)
                {
                    var pStartVn = pStart.ToOffset(vnOffset).Date;
                    var pEndVn = pEnd.ToOffset(vnOffset).Date;

                    var periodTransactions = transactionList
                        .Where(t =>
                        {
                            var tranVnDate = t.TransactionDate.ToOffset(vnOffset).Date;
                            return tranVnDate >= pStartVn && tranVnDate <= pEndVn;
                        })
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

                
                var totalPeriods = response.Periods.Count;
                response.Average = totalPeriods > 0
                    ? Math.Round(response.Total / totalPeriods, 1)
                    : 0;

                return response;
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while handling TransactionCategoryStatisticQuery");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
