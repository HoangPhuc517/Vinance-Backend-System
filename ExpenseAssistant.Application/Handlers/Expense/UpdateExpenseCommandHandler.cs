using ExpenseAssistant.Application.DTOs.Responses.Expense;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Entities;

namespace ExpenseAssistant.Application.Handlers.Expense

{
	public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, ExpenseDetailResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;

        public UpdateExpenseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
        }

        public async Task<ExpenseDetailResponse> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            
            try
            {
                var userId = _userContextService.GetUserId();

                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var expense = await _unitOfWork.GetRepository<Transaction>()
                                         .Entities
                                         .FirstOrDefaultAsync(e => e.Id == request.expenseId && 
                                                                          !e.DeletedTime.HasValue,
                                                                          cancellationToken);
                if (expense == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                if (expense.UserId != userId)
                {
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);
                }


                if (request.updateExpenseRequest.CategoryId != null)
                {
                    var CatePerList = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);
                    if (!CatePerList.Any(c => c.Id == request.updateExpenseRequest.CategoryId))
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                    }
                }

                _mapper.Map(request.updateExpenseRequest, expense);
                expense.UpdateModifiedProperties(null, expense.UserId.ToString());
                expense.TransactionDate = expense.TransactionDate?.ToUniversalTime();

                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);
                await _unitOfWork.SaveAsync();

                var expenseDetail = _mapper.Map<ExpenseDetailResponse>(expense);

                var category = await _categoryLookupService.GetCategoryAsync(expenseDetail.Category.Id);

                expenseDetail.Category.Name = category?.Name ?? "Không xác định";
                expenseDetail.Category.Icon = category?.Icon;


                //if (expense.Invoice != null && !string.IsNullOrEmpty(expense.InvoiceContentType))
                //{
                //    expenseDetail.InvoiceBase64 =
                //        $"data:{expense.InvoiceContentType};base64,{Convert.ToBase64String(expense.Invoice)}";
                //}

                return expenseDetail;

            }
            catch
            {
                throw;
            }
        }
    }
}
