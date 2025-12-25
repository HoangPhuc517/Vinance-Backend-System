using ExpenseAssistant.Domain.Enums.Debt;

namespace ExpenseAssistant.Application.Handlers.Debts
{
    public class DebtTransactionListQueryHandler(
        IUnitOfWork unitOfWork,
        IUserContextService userContextService,
        IMapper mapper
    ) : IRequestHandler<DebtTransactionListQuery, BasePaginatedList<ExpenseListResponse>>
    {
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
                    !d.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var skip = (request.PageIndex - 1) * request.PageSize;

            // 1. Lấy danh sách ngày (group key)
            var dateQuery = UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(t =>
                    t.DebtId == debt.Id &&
                    t.UserId == userId &&
                    !t.DeletedTime.HasValue)
                .Select(t => t.TransactionDate)
                .Distinct()
                .OrderByDescending(d => d);

            var dates = await dateQuery
                .Skip(skip)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // 2. Lấy transactions thuộc các ngày đã phân trang
            var transactions = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Include(t => t.Wallet)
                    .ThenInclude(w => w.Bank)
                .Include(t => t.Wallet)
                    .ThenInclude(w => w.WalletType)
                .Where(t =>
                    t.DebtId == debt.Id &&
                    t.UserId == userId &&
                    !t.DeletedTime.HasValue &&
                    dates.Contains(t.TransactionDate))
                .OrderByDescending(t => t.CreatedTime)
                .ToListAsync(cancellationToken);

            // 3. Map thành DTO
            var response = new BasePaginatedList<ExpenseListResponse>();
            response.Items = new();

            foreach (var date in dates)
            {
                var group = new ExpenseListResponse
                {
                    TransactionDate = date,
                    Expenses = new List<ExpenseResponse>()
                };

                var tranInDay = transactions
                    .Where(t => t.TransactionDate.Date == date.Date)
                    .OrderByDescending(t => t.TransactionDate);

                foreach (var tran in tranInDay)
                {
                    group.Expenses.Add(Mapper.Map<ExpenseResponse>(tran));
                }

                response.Items.Add(group);
            }

            // 4. Category mapping
            if (response.Items.Count > 0)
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
                    .ToDictionaryAsync(c => c.Id, cancellationToken);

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
                response.Items.Sort((a, b) => b.TransactionDate.CompareTo(a.TransactionDate));
            }

            return response;
        }
    }
}
