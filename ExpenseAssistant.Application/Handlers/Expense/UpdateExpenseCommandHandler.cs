using ExpenseAssistant.Application.DTOs.Responses.Expense;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Entities;

namespace ExpenseAssistant.Application.Handlers.Expense

{
	public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdateExpenseCommandHandler> _logger;

        public UpdateExpenseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, IUserContextService userContextService, ILogger<UpdateExpenseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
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
                expense.TransactionDate = expense.TransactionDate.ToUniversalTime();

                await _unitOfWork.GetRepository<Transaction>().UpdateAsync(expense);
                await _unitOfWork.SaveAsync();

                return true;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING expense.");
                throw;
            }
        }
    }
}
