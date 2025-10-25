using ExpenseAssistant.Application.DTOs.Responses.Expense;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Application.Utils.StaticFunction;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExpenseListQueryHandler : IRequestHandler<ExpenseListQuery, BasePaginatedList<ExpenseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryLookupService;

        public ExpenseListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService)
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

                    var startD = DateTimeHelper.ParseToUtc(param.StartDate);
                    var endD = DateTimeHelper.ParseToUtc(param.EndDate);

                if (startD != null && endD != null && startD > endD)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidDateRange);
                }

                var transactionPaginatedList = await _unitOfWork.GetRepository<Transaction>()
                        .GetPaginationWithIncludesAsync
                        (
                        keyword: param.Keyword,
                        predicate: x => (param.StartDate == null || x.TransactionDate.Value.Date >= startD.Value.Date) &&
                                         (param.EndDate == null || x.TransactionDate.Value.Date <= endD.Value.Date) &&
                                         (param.MinAmount == null || x.Amount >= param.MinAmount) &&
                                         (param.MaxAmount == null || x.Amount <= param.MaxAmount) &&
                                         (param.CategoryId == null || x.CategoryId == param.CategoryId) &&
                                         (param.UserId == null || x.UserId == param.UserId) &&
                                         (!x.DeletedTime.HasValue),
                        includes: null,
                        pageIndex: param.PageNumber,
                        pageSize: param.PageSize,
                        orderBy: param.orderByDate != null ? (x => x.TransactionDate) : null,
                        isDescending: param.orderByDate ?? false,
                        cancellationToken: cancellationToken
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
