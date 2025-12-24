namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class ExpenseListQueryHandler : IRequestHandler<ExpenseListQuery, OverviewTransactionReponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly ILogger<ExpenseListQueryHandler> _logger;

        public ExpenseListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, IUserContextService userContextService, ILogger<ExpenseListQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task<OverviewTransactionReponse> Handle(ExpenseListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var response = new OverviewTransactionReponse();
                var param = request.expenseRequest;

                // Validate User
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                // Parse dates
                var startD = DateTimeHelper.ParseToUtc(param.StartDate);
                var endD = DateTimeHelper.ParseToUtc(param.EndDate);
                if (startD != null && endD != null && startD > endD)
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);

                // Build query
                var query = _unitOfWork.GetRepository<Transaction>().Entities.AsNoTracking()
                                .Include(_ => _.Wallet)
                                    .ThenInclude(w => w.Bank)
                                .Include(_ => _.Wallet)
                                    .ThenInclude(w => w.WalletType)
                               .Where(x =>
                                   (startD == null || x.TransactionDate.Date >= startD.Value.Date) &&
                                   (endD == null || x.TransactionDate.Date <= endD.Value.Date) &&
                                   (param.MinAmount == null || x.Amount >= param.MinAmount) &&
                                   (param.MaxAmount == null || x.Amount <= param.MaxAmount) &&
                                   (param.CategoryId == null || x.CategoryId == param.CategoryId) &&
                                   (param.Keyword == null || (x.Note != null && x.Note.Contains(param.Keyword)))&&
                                   (param.WalletId == null || x.WalletId == param.WalletId.Value) &&
                                   x.UserId == userId &&
                                   !x.DeletedTime.HasValue);

                // Order
                query = param.orderByDate == true
                    ? query.OrderBy(x => x.TransactionDate)
                    : query.OrderByDescending(x => x.TransactionDate);

                // Group by date
                var grouped = query.GroupBy(x => x.TransactionDate)
                                   .Select(g => new ExpenseListEntityResponse
                                   {
                                       TransactionDate = g.Key,
                                       Expenses = g.ToList()
                                   });

                grouped = param.orderByDate == true
                    ? grouped.OrderBy(x => x.TransactionDate)
                    : grouped.OrderByDescending(x => x.TransactionDate);

                // Map
                var dayList = _mapper.Map<List<ExpenseListResponse>>(await grouped.ToListAsync());

                // Collect categoryIds
                var categoryIds = dayList.SelectMany(d => d.Expenses.Select(e => e.Category.Id))
                                         .Distinct()
                                         .ToList();

                var categories = await _categoryLookupService.GetCategoriesAsync(categoryIds, null);

                // Process data
                for (int i = dayList.Count - 1; i >= 0; i--)
                {
                    var day = dayList[i];

                    day.TransactionDate = day.TransactionDate.ToOffset(TimeSpan.FromHours(7));

                    foreach (var ex in day.Expenses)
                    {
                        if (categories.TryGetValue(ex.Category.Id, out var cate))
                        {
                            ex.Category.Name = cate.Name;
                            ex.Category.Icon = cate.Icon;
                            ex.Category.Type = cate.Type;
                        }
                        else
                        {
                            ex.Category.Name = "Không xác định";
                        }
                    }

                    // Filter type
                    if (param.CategoryType != null)
                        day.Expenses = day.Expenses
                                        .Where(e => e.Category.Type == param.CategoryType.ToString())
                                        .ToList();

                    // Remove empty group
                    if (!day.Expenses.Any())
                    {
                        dayList.RemoveAt(i);
                        continue;
                    }

                    // Reverse if needed
                    if (param.orderByDate == false)
                        day.Expenses = day.Expenses.Reverse().ToList();

                    // Calculate totals
                    foreach (var ex in day.Expenses)
                    {
                        if (ex.Category.Type!.GetFlowDirection() == FlowDirection.Income)
                            response.TotalIn += ex.Amount;
                        else if (ex.Category.Type!.GetFlowDirection() == FlowDirection.Expense)
                            response.TotalOut += ex.Amount;
                    }
                }

                // Pagination
                var total = dayList.Count;
                var paged = dayList.Skip((param.PageNumber - 1) * param.PageSize)
                                   .Take(param.PageSize)
                                   .ToList();

                response.PaginatedTransactionList =
                    new BasePaginatedList<ExpenseListResponse>(paged, total, param.PageNumber, param.PageSize);

                response.Balance = response.TotalIn - response.TotalOut;

                return response;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING expense list.");
                throw;
            }
        }

    }
}