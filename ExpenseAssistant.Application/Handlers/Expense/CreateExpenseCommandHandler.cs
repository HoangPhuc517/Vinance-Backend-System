using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, Guid>
    {
        private readonly ILogger<CreateExpenseCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryLookupService;

        public CreateExpenseCommandHandler(ILogger<CreateExpenseCommandHandler> logger,
            IUserContextService userContextService,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ICategoryUtil categoryLookupService)
        {
            _logger = logger;
            _userContextService = userContextService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _categoryLookupService = categoryLookupService;
        }

        public async Task<Guid> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                
                if (request.createExpenseRequest.CategoryId != null)
                {
                    var CatePerList = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);
                    if (!CatePerList.Any(c => c.Id == request.createExpenseRequest.CategoryId))
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                    }
                }

                var expense = _mapper.Map<Transaction>(request.createExpenseRequest);
                expense.UserId = userId.Value;
                expense.TransactionDate = expense.TransactionDate?.ToUniversalTime();

                var file = request.createExpenseRequest.Invoice;

                if (file != null && file.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    expense.Invoice = ms.ToArray();
                    expense.InvoiceContentType = file.ContentType;
                }

                await _unitOfWork.GetRepository<Transaction>().InsertAsync(expense);
                await _unitOfWork.SaveAsync();

                return expense.Id;
            }
            catch 
            {
                _logger.LogError("CreateExpense: An error occurred while creating an expense.");
                throw;
            }
        }
    }
}
