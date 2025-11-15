using ExpenseAssistant.Domain.Enums.Debt;

namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class DebtTransactionListQueryHandler(
        ILogger<DebtTransactionListQueryHandler> logger,
        IUnitOfWork unitOfWork,
        IUserContextService userContextService,
        IMapper mapper
    ) : IRequestHandler<DebtTransactionListQuery, BasePaginatedList<ExpenseListResponse>>
    {
        private ILogger<DebtTransactionListQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<BasePaginatedList<ExpenseListResponse>> Handle(
            DebtTransactionListQuery request,
            CancellationToken cancellationToken
        )
        {
            var userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var debt = await UnitOfWork.GetRepository<Debt>()
                .Entities
                .FirstOrDefaultAsync(d =>
                    d.Id == request.Id &&
                    d.UserId == userId &&
                    !d.DeletedTime.HasValue)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var skip = (request.PageIndex - 1) * request.PageSize;

            // 1. Lấy danh sách ngày (group key)
            var dateQuery = UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(t =>
                    t.DebtId == debt.Id &&
                    t.UserId == userId &&
                    !t.DeletedTime.HasValue)
                .Select(t => t.TransactionDate.Date)
                .Distinct()
                .OrderByDescending(d => d);

            var dates = await dateQuery
                .Skip(skip)
                .Take(request.PageSize)
                .ToListAsync();

            // 2. Lấy transactions thuộc các ngày đã phân trang
            var transactions = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(t =>
                    t.DebtId == debt.Id &&
                    t.UserId == userId &&
                    !t.DeletedTime.HasValue &&
                    dates.Contains(t.TransactionDate.Date))
                .OrderByDescending(t => t.CreatedTime)
                .ToListAsync();

            // 3. Map thành DTO
            var response = new BasePaginatedList<ExpenseListResponse>();
            response.Items = new();

            foreach (var date in dates)
            {
                var group = new ExpenseListResponse
                {
                    TransactionDate = new DateTimeOffset(date, TimeSpan.Zero).ToOffset(TimeSpan.FromHours(7)),
                    Expenses = new List<ExpenseResponse>()
                };

                var tranInDay = transactions
                    .Where(t => t.TransactionDate.Date == date)
                    .OrderByDescending(t => t.TransactionDate);

                foreach (var tran in tranInDay)
                {
                    group.Expenses.Add(Mapper.Map<ExpenseResponse>(tran));
                }

                response.Items.Add(group);
            }

            // 4. Category mapping
            if (response.Items.Any())
            {
                // DebtType: Borrow → CategoryType.Repay
                // DebtType: Lend   → CategoryType.DebtCollection
                var categoryType = debt.Type == DebtType.Borrow.ToString()
                    ? CategoryType.Repay
                    : CategoryType.DebtCollection;

                // Lấy categories theo 2 type
                var categories = await UnitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .Where(c =>
                        c.Type == debt.Type ||                  // Borrow / Lend
                        c.Type == categoryType.ToString())       // Repay / DebtCollection
                    .ToDictionaryAsync(c => c.Id);

                foreach (var dayGroup in response.Items)
                {
                    foreach (var expense in dayGroup.Expenses)
                    {
                        if (categories.TryGetValue(expense.Category.Id, out var cat))
                        {
                            expense.Category.Name = cat.Name;
                            expense.Category.Icon = cat.Icon;
                            expense.Category.Type = cat.Type;
                        }
                    }
                }
                response.Items.OrderByDescending(s => s.TransactionDate);
            }

            return response;
        }
    }
}
