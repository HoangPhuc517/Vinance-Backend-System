using ExpenseAssistant.Application.DTOs.Responses.Expense;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExpenseListQueryHandler : IRequestHandler<ExpenseListQuery, BasePaginatedList<ExpenseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryLookupService _categoryLookupService;

        public ExpenseListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryLookupService categoryLookupService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
        }

            public async Task<BasePaginatedList<ExpenseResponse>> Handle(ExpenseListQuery expenseListQuery, CancellationToken cancellationToken)
            {
                try
                {
                    var param = expenseListQuery.expenseRequest;

                    var startD = param.StartDate?.ToUniversalTime();
                    var endD = param.EndDate?.ToUniversalTime();

                    var transactionPaginatedList = await _unitOfWork.GetRepository<Transaction>()
                        .GetPaginationWithIncludesAsync
                        (
                        keyword: param.Keyword,
                        predicate: x => (param.StartDate == null || x.TransactionDate >= startD) &&
                                         (param.EndDate == null || x.TransactionDate <= endD) &&
                                         (param.MinAmount == null || x.Amount >= param.MinAmount) &&
                                         (param.MaxAmount == null || x.Amount <= param.MaxAmount) &&
                                         (param.CategoryId == null || x.CategoryId == param.CategoryId) &&
                                         (param.UserId == null || x.UserId == param.UserId) &&
                                         (!x.DeletedTime.HasValue),
                        includes: null,
                        pageIndex: param.PageNumber,
                        pageSize: param.PageSize,
                        orderBy: param.orderByDate != null ? (x => x.TransactionDate) : null,
                        isDescending: param.orderByDate ?? false
                    );

                var expensePaginatedList = _mapper.Map<BasePaginatedList<ExpenseResponse>>(transactionPaginatedList);

                if (expensePaginatedList.Items.Any())
                {
                    var categoryIds = expensePaginatedList.Items
                                                          .Select(e => e.Category.Id)
                                                          .Distinct()
                                                          .ToList();

                    var categories = await _categoryLookupService.GetCategoriesAsync(categoryIds, null);

                    foreach (var expense in expensePaginatedList.Items)
                    {
                        if (categories.TryGetValue(expense.Category.Id, out var category))
                        {
                            expense.Category.Name = category.Name;
                            expense.Category.Icon = category.Icon;
                        }
                        else
                        {
                            expense.Category.Name = "Không xác định";
                            expense.Category.Icon = null;
                        }
                    }
                }


                return expensePaginatedList;
            }
            catch
            {
                throw;
            }
        }
    }
}
