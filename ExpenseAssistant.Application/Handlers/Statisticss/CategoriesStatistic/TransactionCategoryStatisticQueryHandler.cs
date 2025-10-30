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

                // === 1. Parse ngày theo múi giờ VN, sau đó đổi về UTC ===
                var startUtc = DateTimeHelper.ParseToUtc(param.StartDate);
                var endUtc = DateTimeHelper.ParseToUtc(param.EndDate);

                if (startUtc is null || endUtc is null || startUtc > endUtc)
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);

                // === 2. Lấy dữ liệu trong khoảng UTC (đúng chuẩn DB lưu) ===
                var transactionList = await _unitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(t =>
                        t.UserId == userId &&
                        !t.DeletedTime.HasValue &&
                        t.CategoryId.HasValue &&
                        (param.CategoryId == null || t.CategoryId == param.CategoryId) &&
                        t.TransactionDate.HasValue &&
                        t.TransactionDate.Value >= startUtc.Value &&
                        t.TransactionDate.Value <= endUtc.Value)
                    .ToListAsync(cancellationToken);

                if (!transactionList.Any())
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var response = new TransactionCategoryStatisticResponse();

                // === 3. Chia khoảng thời gian theo tuần hoặc tháng ===
                var periods = param.PeriodType == PeriodType.Monthly
                    ? TransactionStatisticHelper.SplitIntoMonths(startUtc.Value, endUtc.Value)
                    : TransactionStatisticHelper.SplitIntoWeeks(startUtc.Value, endUtc.Value);

                var vnOffset = TimeSpan.FromHours(7);

                // === 4. Nhóm giao dịch theo khoảng thời gian (theo giờ VN) ===
                foreach (var (pStart, pEnd, index) in periods)
                {
                    var pStartVn = pStart.ToOffset(vnOffset).Date;
                    var pEndVn = pEnd.ToOffset(vnOffset).Date;

                    var periodTransactions = transactionList
                        .Where(t =>
                        {
                            var tranVnDate = t.TransactionDate!.Value.ToOffset(vnOffset).Date;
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

                // === 5. Tính trung bình ===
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
