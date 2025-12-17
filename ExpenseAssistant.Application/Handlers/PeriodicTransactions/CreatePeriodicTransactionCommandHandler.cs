namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class CreatePeriodicTransactionCommandHandler : IRequestHandler<CreatePeriodicTransactionCommand>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IPeriodicTransationUtil _periodicTransationUtil;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<CreatePeriodicTransactionCommandHandler> _logger;
        public CreatePeriodicTransactionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, ILogger<CreatePeriodicTransactionCommandHandler> logger, ICategoryUtil categoryUtil, IPeriodicTransationUtil periodicTransationUtil)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _logger = logger;
            _categoryUtil = categoryUtil;
            _periodicTransationUtil = periodicTransationUtil;
        }
        public async Task Handle(CreatePeriodicTransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.PeriodicTransactionRequest;

                var transactionDate = DateTimeHelper.ParseToUtc(param.TransactionDate);
                var startDate = DateTimeHelper.ParseToUtc(param.StartDate);
                var endDate = DateTimeHelper.ParseToUtc(param.EndDate);
                var nowUtc = DateTime.UtcNow.AddDays(-1);
                var today = new DateTimeOffset(nowUtc.Year, nowUtc.Month, nowUtc.Day, 0, 0, 0, startDate!.Value.Offset);


                if (startDate >= endDate)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidPeriodicTransactionDate);
                }


                if (endDate.HasValue && param.NumberOfRepetitions.HasValue)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageOnlyEndDateOrNumberOfRepetitions);
                }



                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var categories = await _categoryUtil.GetCategoriesByUserIdAsync(userId.Value);

                if (!categories.Any(_ => _.Id == param.CategoryId))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                }

                var periodicTransaction = _mapper.Map<PeriodicTransaction>(request.PeriodicTransactionRequest);

                periodicTransaction.UserId = userId.Value;
                periodicTransaction.EndDate = endDate;
                periodicTransaction.StartDate = startDate!.Value;

                periodicTransaction.TransactionDate = _periodicTransationUtil.CalculateTransactionDateValid(startDate!.Value, periodicTransaction);

                var walletCash = await _unitOfWork.GetRepository<Wallet>()
                                                  .Entities
                                                  .AsNoTracking()
                                                  .FirstOrDefaultAsync(w => w.UserId == userId
                                                                    && w.WalletType.Code == WalletTypeCodeEnum.CASH.ToString()
                                                                    && !w.DeletedTime.HasValue,
                                                               cancellationToken);

                if (walletCash == null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCashWalletNotFound);

                periodicTransaction.WalletId = walletCash.Id;

                await _unitOfWork.GetRepository<PeriodicTransaction>().InsertAsync(periodicTransaction);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while CREATING a periodic transaction.");
                throw;
            }
        }
    }
}
