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
            _unitOfWork.BeginTransaction();
            try
            {
                var param = request.createExpenseRequest;  

                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var CatePerList = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);
                if (!CatePerList.Any(c => c.Id == param.CategoryId))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                }

                var expense = _mapper.Map<Transaction>(param);
                expense.UserId = userId.Value;

                var file = param.Invoice;

                if (file != null && file.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);

                    var invoice = new Invoice
                    {
                        ImageByte = ms.ToArray(),
                        Type = file.ContentType,
                        AESKey = "",
                        SizeNumberKb = (file.Length) / 1024.0,
                        TransactionId = expense.Id
                    };
                    await _unitOfWork.GetRepository<Invoice>().InsertAsync(invoice);
                }

                await _unitOfWork.GetRepository<Transaction>().InsertAsync(expense);
                
                await _unitOfWork.SaveAsync();

                _unitOfWork.CommitTransaction();


                return expense.Id;
            }
            catch (BaseException ex)
            {
                _unitOfWork.RollBack();
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex, "An error occurred while CREATTING expense.");
                throw;
            }
        }
    }
}
