namespace ExpenseAssistant.Application.Handlers.Expense
{
	public class OcrExpenseCommandHandler : IRequestHandler<OcrExpenseCommand, ExpenseOcrResponse>
    {
        private readonly ILogger _logger;
        private readonly IOcrService _ocrService;
        private readonly IUserContextService _userContext;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IFeaturePermissionUtil _featurePermissionUtil;
        
        public OcrExpenseCommandHandler(
            ILogger<OcrExpenseCommandHandler> logger,
            IOcrService ocrService,
            IUserContextService userContext,
            ICategoryUtil categoryUtil,
            IFeaturePermissionUtil featurePermissionUtil)
        {
            _logger = logger;
            _ocrService = ocrService;
            _userContext = userContext;
            _categoryUtil = categoryUtil;
            _featurePermissionUtil = featurePermissionUtil;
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

                // Increment OCR usage count after successful OCR
                await _featurePermissionUtil.IncrementFeatureUsageAsync(userId.Value, FeatureType.OcrExpense);

                return ocrResult;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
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
