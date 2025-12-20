namespace ExpenseAssistant.Application.Handlers.Statisticss.CategoriesStatistic
{
    public class TransactionStateStatisticQueryHandler
        : IRequestHandler<TransactionStateStatisticQuery, TransactionStateResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<TransactionStateStatisticQueryHandler> _logger;

        public TransactionStateStatisticQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<TransactionStateStatisticQueryHandler> logger,
            IUserContextService userContextService,
            ICategoryUtil categoryUtil)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userContextService = userContextService;
            _categoryUtil = categoryUtil;
        }

        public async Task<TransactionStateResponse> Handle(
            TransactionStateStatisticQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new UnauthorizedAccessException("User is not authorized.");

                var param = request.Request;
                
                var startDate = DateTimeHelper.ParseToUtc(param.StartDate);
                var endDate = DateTimeHelper.ParseToUtc(param.EndDate);

                if (startDate != null && endDate != null && startDate > endDate || startDate == null && endDate == null)
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);

                
                var transactions = await _unitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(t => t.UserId == userId
                                && !t.DeletedTime.HasValue
                                && t.TransactionDate.Date >= startDate!.Value.Date
                                && t.TransactionDate.Date <= endDate!.Value.Date
                                && (param.WalletId == null || t.WalletId == param.WalletId))
                    .ToListAsync(cancellationToken);

                if (!transactions.Any())
                {
                    var responseN = new TransactionStateResponse();
                    return responseN;
                }



                var categoryIds = transactions
                    .Select(t => t.CategoryId)
                    .Distinct()
                    .ToList();


                var categories = await _categoryUtil.GetCategoriesAsync(categoryIds, userId);

                if (param.State != State.Income)
                {
                    categories = categories.Where(c => c.Value.Type == CategoryType.Expense.ToString()
                                                    || c.Value.Type == CategoryType.Saving.ToString())
                                           .ToDictionary(k => k.Key, v => v.Value);
                }

                categories = categories.Where(c => c.Value.Type == param.State.ToString())
                                       .ToDictionary(k => k.Key, v => v.Value);


                var response = new TransactionStateResponse();
                var totalDays = (endDate!.Value.Date - startDate!.Value.Date).TotalDays + 1;

                foreach (var categoryPair in categories)
                {
                    var totalAmount = transactions
                        .Where(t => t.CategoryId == categoryPair.Key)
                        .Sum(t => t.Amount);

                    var transactionCount = transactions.Where(t => t.CategoryId == categoryPair.Key)
                                                       .Count();

                    response.CategoryTotal.Add(new CategoryTotal
                    {
                        Id = categoryPair.Value.Id,
                        Name = categoryPair.Value.Name,
                        Icon = categoryPair.Value?.Icon,
                        AmountTotal = totalAmount
                    });

                    response.Total += totalAmount;
                    response.TransactionCount += transactionCount;
                }

                response.AveragePerDay = totalDays > 0 ? Math.Round(response.Total / (decimal)totalDays , 1) : 0;

                response.Max = response.CategoryTotal.Any()? response.CategoryTotal.Max(c => c.AmountTotal): 0;

                return response;
            }
            catch
            {
                _logger.LogError("Error occurred while handling TransactionStateStatisticQuery");
                throw;
            }
        }
    }
}
