using ExpenseAssistant.Application.Queries.Event;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class EventDetailQueryHandler(ILogger<EventDetailQueryHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper, ICategoryUtil categoryUtil) : IRequestHandler<EventDetailQuery, GetEventDetailResponse>
    {
        private ILogger<EventDetailQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICategoryUtil CategoryLookupUtil => categoryUtil;

        public async Task<GetEventDetailResponse> Handle(EventDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = UserContextService.GetUserId()
                    ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var eventDetail = await UnitOfWork.GetRepository<Event>()
                    .Entities
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s =>
                        s.UserId == userId &&
                        s.Id == request.Id &&
                        !s.DeletedTime.HasValue,
                        cancellationToken)
                    ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var result = Mapper.Map<GetEventDetailResponse>(eventDetail);

                var transactionList = await UnitOfWork.GetRepository<Transaction>()
                    .Entities
                    .Where(s =>
                        s.UserId == userId &&
                        s.EventId == result.Id &&
                        !s.DeletedTime.HasValue)
                    .OrderBy(s => s.TransactionDate)
                    .ToListAsync(cancellationToken: cancellationToken);

                result.AmountUsed = transactionList.Sum(t => t.Amount);

                if (transactionList.Count > 0)
                {
                    var categoryIds = transactionList.Select(e => e.CategoryId)
                                                     .Distinct()
                                                     .ToList();

                    var categories = await CategoryLookupUtil.GetCategoriesAsync(categoryIds, null);


                    foreach (var transaction in transactionList)
                    {
                        var categoryInfo = new CategoryInfo { Id = transaction.CategoryId };
                        if (categories.TryGetValue(transaction.CategoryId, out var category))
                        {
                            categoryInfo.Name = category.Name;
                            categoryInfo.Icon = category.Icon;
                        }
                        else
                        {
                            categoryInfo.Name = "Không xác định";
                            categoryInfo.Icon = null;
                        }
                        if (result.TransactionGroups.Count == 0 ||
                            result.TransactionGroups[^1].TransactionDate.Date != transaction.TransactionDate.Date)
                        {
                            result.TransactionGroups.Add(new TransactionDateGroup
                            {
                                TransactionDate = transaction.TransactionDate.Date
                            });
                        }
                        result.TransactionGroups[^1].Transactions.Add(new EventTransaction
                        {
                            Id = transaction.Id,
                            Amount = transaction.Amount,
                            Category = categoryInfo,
                        });
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get event detail. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
