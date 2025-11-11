using ExpenseAssistant.Application.DTOs.Responses.Expense;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExpenseDetailQueryHandler : IRequestHandler<ExpenseDetailQuery, ExpenseDetailResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly ILogger<ExpenseDetailQueryHandler> _logger;
        public ExpenseDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, ILogger<ExpenseDetailQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _logger = logger;
        }
        public async Task<ExpenseDetailResponse> Handle(ExpenseDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.GetRepository<Transaction>()
                                                   .Entities
                                                   .FirstOrDefaultAsync(x => x.Id == request.expenseId
                                                                          && !x.DeletedTime.HasValue,
                                                                          cancellationToken);

                if (transaction == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                var expenseDetailResponse = _mapper.Map<ExpenseDetailResponse>(transaction);

                var category = await _categoryLookupService.GetCategoryAsync(expenseDetailResponse.Category.Id);

                expenseDetailResponse.Category.Name = category?.Name ?? "Không xác định";
                expenseDetailResponse.Category.Icon = category?.Icon;
                expenseDetailResponse.Category.Type = category?.Type;

                if (transaction.Invoice != null)
                {
                    expenseDetailResponse.InvoiceBase64 =
                        $"data:{transaction.Invoice.Type};base64,{Convert.ToBase64String(transaction.Invoice.ImageByte)}";
                }

                return expenseDetailResponse;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING expense detail.");
                throw;
            }
        }
    }
}
