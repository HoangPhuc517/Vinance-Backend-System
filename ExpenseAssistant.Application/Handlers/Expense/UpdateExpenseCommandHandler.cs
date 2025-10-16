
using ExpenseAssistant.Application.DTOs.Responses;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, ExpenseDetailResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryLookupService _categoryLookupService;

        public UpdateExpenseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryLookupService categoryLookupService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
        }

        public async Task<ExpenseDetailResponse> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            
            try
            {
                var expense = await _unitOfWork.GetRepository<Transaction>()
                                         .Entities
                                         .FirstOrDefaultAsync(e => e.Id == request.expenseId && 
                                                                          !e.DeletedTime.HasValue);
                if (expense == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                
                _mapper.Map(request.updateExpenseRequest, expense);
                expense.UpdateModifiedProperties(null, expense.UserId.ToString());
                expense.TransactionDate = expense.TransactionDate.ToUniversalTime();

                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);
                await _unitOfWork.SaveAsync();

                var expenseDetail = _mapper.Map<ExpenseDetailResponse>(expense);

                var category = await _categoryLookupService.GetCategoryAsync(expense.CategoryId);

                expenseDetail.CategoryName = category?.Name ?? "Không xác định";
                expenseDetail.CategoryIcon = category?.Icon;


                if (expense.Invoice != null && !string.IsNullOrEmpty(expense.InvoiceContentType))
                {
                    expenseDetail.InvoiceBase64 =
                        $"data:{expense.InvoiceContentType};base64,{Convert.ToBase64String(expense.Invoice)}";
                }

                return expenseDetail;

            }
            catch
            {
                throw;
            }
        }
    }
}
