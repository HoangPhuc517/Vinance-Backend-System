using System.Text;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExpenseDetailQueryHandler : IRequestHandler<ExpenseDetailQuery, ExpenseDetailResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRsaService _rsaService;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly ILogger<ExpenseDetailQueryHandler> _logger;

        public ExpenseDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryLookupService, ILogger<ExpenseDetailQueryHandler> logger, IRsaService rsaService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryLookupService = categoryLookupService;
            _logger = logger;
            _rsaService = rsaService;
        }

        public async Task<ExpenseDetailResponse> Handle(ExpenseDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.GetRepository<Transaction>()
                                                   .Entities
                                                   .Include(_ => _.Invoice)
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
                    var hexAesKey = _rsaService.Decrypt(transaction.Invoice.AESKey);

                    var decryptedBytes = _rsaService.DecryptImage(transaction.Invoice.ImageByte, hexAesKey);

                    var base64String = Encoding.UTF8.GetString(decryptedBytes);

                    expenseDetailResponse.InvoiceBase64 =
                        $"data:{transaction.Invoice.Type};base64,{base64String}";
                }

                var wallet = await _unitOfWork.GetRepository<Wallet>()
                                              .Entities
                                              .Include(_ => _.WalletType)
                                              .FirstOrDefaultAsync(w => w.Id == transaction.WalletId,
                                                                   cancellationToken);

                expenseDetailResponse.Wallet = _mapper.Map<WalletResponse>(wallet);

                return expenseDetailResponse;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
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