
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class OcrExpenseCommandHandler : IRequestHandler<OcrExpenseCommand, ExpenseOcrResponse>
    {
        private readonly ILogger _logger;
        private readonly IOcrService _ocrService;
        private readonly IUserContextService _userContext;
        private readonly ICategoryUtil _categoryUtil;
        public OcrExpenseCommandHandler(ILogger<OcrExpenseCommandHandler> logger,
            IOcrService ocrService,
            IUserContextService userContext,
            ICategoryUtil categoryUtil)
        {
            _logger = logger;
            _ocrService = ocrService;
            _userContext = userContext;
            _categoryUtil = categoryUtil;
        }
        public async Task<ExpenseOcrResponse> Handle(OcrExpenseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContext.GetUserId();  
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var categories = await _categoryUtil.GetCategoriesByUserIdAsync(userId);

                var ocrResult = await _ocrService.ExpenseOcrProcess(request.InvoiceFile, categories);

                return ocrResult;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while PROCESSING OCR for expense.");
                throw;
            }
        }
    }
}
