    using ExpenseAssistant.Domain.Bases;
    using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

    namespace ExpenseAssistant.Application.Handlers.Expense
    {
        public class ExpenseListQueryHandler : IRequestHandler<ExpenseListQuery, BasePaginatedList<ExpenseListResponse>>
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

            public async Task<BasePaginatedList<ExpenseListResponse>> Handle(ExpenseListQuery expenseListQuery, CancellationToken cancellationToken)
            {
                try
                {

                    var userId = _userContextService.GetUserId();
                    if (userId == null || userId == Guid.Empty)
                    {
                        throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                    }

                    var param = expenseListQuery.expenseRequest;

                    var startD = DateTimeHelper.ParseToUtc(param.StartDate);
                    var endD = DateTimeHelper.ParseToUtc(param.EndDate);

                    if (startD != null && endD != null && startD > endD)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);
                    }

                    var transactionQuery = _unitOfWork.GetRepository<Transaction>().Entities.AsNoTracking()
                                       .Where(x => (param.StartDate == null || x.TransactionDate.Date >= startD.Value.Date) &&
                                                   (param.EndDate == null || x.TransactionDate.Date <= endD.Value.Date) &&
                                                   (param.MinAmount == null || x.Amount >= param.MinAmount) &&
                                                   (param.MaxAmount == null || x.Amount <= param.MaxAmount) &&
                                                   (param.CategoryId == null || x.CategoryId == param.CategoryId) &&
                                                   (param.Keyword == null || (x.Note != null && x.Note.Contains(param.Keyword))) &&
                                                   (x.UserId == userId) &&
                                                   (!x.DeletedTime.HasValue));

                    transactionQuery = param.orderByDate switch
                    {
                        true => transactionQuery.OrderBy(x => x.TransactionDate),
                        false => transactionQuery.OrderByDescending(x => x.TransactionDate),
                        _ => transactionQuery
                    };

                var tranGrouped = transactionQuery.GroupBy(x => x.TransactionDate)
                                                   .Select(n => new ExpenseListEntityResponse
                                                   {
                                                       TransactionDate = n.Key,
                                                       Expenses = n.ToList()
                                                   });
                var countItem = await tranGrouped.CountAsync();
                tranGrouped = param.orderByDate switch
                {
                    true => tranGrouped.OrderBy(x => x.TransactionDate),
                    false => tranGrouped.OrderByDescending(x => x.TransactionDate),
                    _ => tranGrouped
                };

                tranGrouped = tranGrouped.Skip((param.PageNumber - 1) * param.PageSize)
                                         .Take(param.PageSize);


                var tranReponse = _mapper.Map<List<ExpenseListResponse>>(await tranGrouped.ToListAsync());
                var categoryIds = new List<Guid>();
                foreach (var day in tranReponse)
                {
                    var cateIs = day.Expenses
                                    .Select(d => d.Category.Id)
                                    .Distinct()
                                    .ToList();
                    categoryIds.AddRange(cateIs);
                }

                categoryIds = categoryIds.Distinct().ToList();

                var categories = await _categoryLookupService.GetCategoriesAsync(categoryIds, null);

                foreach (var day in tranReponse)
                {
                    day.TransactionDate = day.TransactionDate.ToOffset(TimeSpan.FromHours(7));
                    foreach (var expense in day.Expenses)
                    {
                        if (categories.TryGetValue(expense.Category.Id, out var category))
                        {
                            expense.Category.Name = category.Name;
                            expense.Category.Icon = category.Icon;
                            expense.Category.Type = category.Type;
                        }
                        else
                        {
                            expense.Category.Name = "Không xác định";
                            expense.Category.Icon = null;
                            expense.Category.Type = null;
                        }
                    }
                    if (param.CategoryType != null)
                    {
                        day.Expenses = day.Expenses
                                          .Where(e => e.Category.Type == param.CategoryType.ToString())
                                          .ToList();
                    }
                }

                

                var pagging = new BasePaginatedList<ExpenseListResponse>(tranReponse, countItem, param.PageNumber, param.PageSize);

                return pagging;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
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
