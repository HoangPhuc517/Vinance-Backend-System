using ExpenseAssistant.Application.Queries.Expense;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExpenseDetailQueryHandler : IRequestHandler<ExpenseDetailQuery, ExpenseDetailResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryLookupService _categoryLookupService;
        public ExpenseDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryLookupService categoryLookupService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
        }
        public async Task<ExpenseDetailResponse> Handle(ExpenseDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.GetRepository<Transaction>()
                                                   .Entities
                                                   .FirstOrDefaultAsync(x => x.Id == request.expenseId
                                                                          && !x.DeletedTime.HasValue);

                if (transaction == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                var expenseDetailResponse = _mapper.Map<ExpenseDetailResponse>(transaction);

                var category = await _categoryLookupService.GetCategoryAsync((Guid)transaction.CategoryId);

                expenseDetailResponse.CategoryName = category?.Name ?? "Không xác định";
                expenseDetailResponse.CategoryIcon = category?.Icon;

                if (transaction.Invoice != null && !string.IsNullOrEmpty(transaction.InvoiceContentType))
                {
                    expenseDetailResponse.InvoiceBase64 =
                        $"data:{transaction.InvoiceContentType};base64,{Convert.ToBase64String(transaction.Invoice)}";
                }

                return expenseDetailResponse;
            }
            catch
            {
                throw;
            }
        }
    }
}
