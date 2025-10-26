using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Application.Utils.StaticFunction;

namespace ExpenseAssistant.Application.Handlers.Statistic.Categories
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

                
                var startDate = DateTimeHelper.ParseToUtc(request.Request.StartDate);
                var endDate = DateTimeHelper.ParseToUtc(request.Request.EndDate);

                if ((startDate != null && endDate != null && startDate > endDate) || (startDate == null && endDate == null))
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);

                
                var transactions = await _unitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(t => t.UserId == userId
                                && !t.DeletedTime.HasValue
                                && t.CategoryId.HasValue
                                && t.TransactionDate >= startDate
                                && t.TransactionDate <= endDate)
                    .ToListAsync(cancellationToken);

                if (!transactions.Any())
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                
                var categoryIds = transactions
                    .Select(t => t.CategoryId!.Value)
                    .Distinct()
                    .ToList();


                var categories = await _categoryUtil.GetCategoriesAsync(categoryIds, userId);

                categories = categories.Where(c => c.Value.Type == request.Request.State.ToString())
                                       .ToDictionary(k => k.Key, v => v.Value);


                var response = new TransactionStateResponse();
                var totalDays = (endDate!.Value.Date - startDate!.Value.Date).TotalDays + 1;

                foreach (var categoryPair in categories)
                {
                    var totalAmount = transactions
                        .Where(t => t.CategoryId == categoryPair.Key)
                        .Sum(t => t.Amount);

                    response.CategoryTotal.Add(new CategoryTotal
                    {
                        Id = categoryPair.Value.Id,
                        Name = categoryPair.Value.Name,
                        Icon = categoryPair.Value.Icon,
                        AmountTotal = totalAmount
                    });

                    response.Total += totalAmount;
                }

                response.AveragePerDay = totalDays > 0 ? Math.Round(response.Total / (decimal)totalDays , 1) 
                                                       : 0;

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
