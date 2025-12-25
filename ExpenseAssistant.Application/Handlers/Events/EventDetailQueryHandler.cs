using ExpenseAssistant.Application.Queries.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class EventDetailQueryHandler(
        IUnitOfWork unitOfWork,
        IUserContextService userContextService,
        IMapper mapper,
        ICategoryUtil categoryUtil
    ) : IRequestHandler<EventDetailQuery, GetEventDetailResponse>
    {
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICategoryUtil CategoryLookupUtil => categoryUtil;

        public async Task<GetEventDetailResponse> Handle(EventDetailQuery request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var eventDetail = await UnitOfWork.GetRepository<Event>()
                .Entities
                .AsNoTracking()
                .Include(s => s.EventMembers.Where(em => !em.DeletedTime.HasValue))
                .FirstOrDefaultAsync(s =>
                    (s.EventMembers.Any(e => e.UserId == userId && !e.DeletedTime.HasValue) 
                    || s.UserId == userId) &&
                    s.Id == request.Id &&
                    !s.DeletedTime.HasValue,
                    cancellationToken)
                ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            bool isGroup = eventDetail.EventMembers.Any();

            var result = Mapper.Map<GetEventDetailResponse>(eventDetail);

            result.IsOwner = eventDetail.UserId == userId;

            var skip = (request.PageIndex - 1) * request.PageSize;

            // 1. Group key = ngày giao dịch
            var dateQuery = UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(t =>
                    t.EventId == eventDetail.Id &&
                    !t.DeletedTime.HasValue)
                .Select(t => t.TransactionDate)
                .Distinct()
                .OrderByDescending(d => d);

            var groupDates = await dateQuery
                .Skip(skip)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // Không có giao dịch nào
            if (groupDates.Count == 0)
                return result;

            // 2. Lấy transaction thuộc các ngày đã paging
            var transactions = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Include(t => t.Wallet)
                    .ThenInclude(w => w.Bank)
                .Include(t => t.Wallet)
                    .ThenInclude(w => w.WalletType)
                .Where(t =>
                    t.EventId == eventDetail.Id &&
                    !t.DeletedTime.HasValue &&
                    groupDates.Contains(t.TransactionDate))
                .Include(s => s.User)
                .OrderByDescending(t => t.CreatedTime)
                .ToListAsync(cancellationToken);

            // Tổng tiền đã dùng
            result.AmountUsed = transactions.Sum(t => t.Amount);

            // Lấy Category meta
            var categoryIds = transactions.Select(t => t.CategoryId)
                                          .Distinct()
                                          .ToList();

            var categories = await CategoryLookupUtil.GetCategoriesAsync(categoryIds, null);

            result.TransactionGroups = new();

            // 3. Tạo transaction groups
            foreach (var date in groupDates.OrderByDescending(d => d))
            {
                var group = new TransactionDateGroup
                {
                    TransactionDate = date,
                    Transactions = new()
                };

                var tranInDay = transactions
                    .Where(t => t.TransactionDate.Date == date.Date)
                    .OrderByDescending(t => t.TransactionDate);

                foreach (var tran in tranInDay)
                {
                    var categoryInfo = new CategoryInfo
                    {
                        Id = tran.CategoryId
                    };

                    if (categories.TryGetValue(tran.CategoryId, out var cat))
                    {
                        categoryInfo.Name = cat.Name;
                        categoryInfo.Icon = cat.Icon;
                    }
                    else
                    {
                        categoryInfo.Name = "Không xác định";
                    }

                    group.Transactions.Add(new EventTransaction
                    {
                        Id = tran.Id,
                        FullName = isGroup ? tran.User.FullName : null,
                        AvatarUrl = isGroup ? tran.User.AvatarUrl : null,
                        Amount = tran.Amount,
                        Category = categoryInfo,
                        Wallet = Mapper.Map<WalletResponse>(tran.Wallet)
                    });
                }

                result.TransactionGroups.Add(group);
            }

            return result;
        }
    }
}