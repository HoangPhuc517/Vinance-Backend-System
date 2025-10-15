using ExpenseAssistant.Application.Queries.Expense;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExpenseDetailQueryHandler : IRequestHandler<ExpenseDetailQuery, ExpenseDetailResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ExpenseDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ExpenseDetailResponse> Handle(ExpenseDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = _unitOfWork.GetRepository<Transaction>()
                                             .Entities
                                             .FirstOrDefault(x => x.Id == request.expenseId
                                                               && !x.DeletedTime.HasValue);
                
                if (transaction == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                else
                {
                    var expenseDetailResponse = _mapper.Map<ExpenseDetailResponse>(transaction);

                    var categoryName = (await _unitOfWork.GetRepository<DefaultCategory>()
                                                 .Entities
                                                 .FirstOrDefaultAsync(c => c.Id == transaction.CategoryId))
                                                 ?.Name;
                    expenseDetailResponse.CategoryName = categoryName;

                    if (transaction.Invoice != null && !string.IsNullOrEmpty(transaction.InvoiceContentType))
                    {
                        expenseDetailResponse.InvoiceBase64 =
                            $"data:{transaction.InvoiceContentType};base64,{Convert.ToBase64String(transaction.Invoice)}";
                    }

                    return expenseDetailResponse;
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
