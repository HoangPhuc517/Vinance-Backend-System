namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class CreatePeriodicTransactionCommandHandler : IRequestHandler<CreatePeriodicTransactionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly ICategoryUtil _categoryUtil;
        private readonly ILogger<CreatePeriodicTransactionCommandHandler> _logger;
        public CreatePeriodicTransactionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, ILogger<CreatePeriodicTransactionCommandHandler> logger, ICategoryUtil categoryUtil)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _logger = logger;
            _categoryUtil = categoryUtil;
        }
        public async Task Handle(CreatePeriodicTransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.PeriodicTransactionRequest;

                var transactionDate = DateTimeHelper.ParseToUtc(param.TransactionDate);
                var endDate = DateTimeHelper.ParseToUtc(param.EndDate);

                if (transactionDate >= endDate)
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

                var dupCheck = await _unitOfWork.GetRepository<PeriodicTransaction>()
                                          .Entities
                                          .FirstOrDefaultAsync(p => p.Note.Contains(param.Note)
                                                            && p.Amount == param.Amount
                                                            && p.TransactionDate.Date == transactionDate.Value.Date
                                                            && p.TypeOfPeriod == param.TypeOfPeriod.ToString()
                                                            && p.NumberOfPeriods == param.NumberOfPeriods
                                                            && p.NumberOfRepetitions == param.NumberOfRepetitions
                                                            && p.EndDate == endDate
                                                            && p.NumberOfRepetitions == param.NumberOfRepetitions
                                                            && p.CategoryId == param.CategoryId
                                                            && p.UserId == userId
                                                            && !p.DeletedTime.HasValue,
                                                            cancellationToken);

                if (dupCheck != null)
                {
                    throw new BaseException(StatusCodes.Status409Conflict, dupCheck.Id.ToString());
                }

                var categories = await _categoryUtil.GetCategoriesByUserIdAsync(userId.Value);

                if (!categories.Any(_ => _.Id == param.CategoryId))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                }

                var periodicTransaction = _mapper.Map<PeriodicTransaction>(request.PeriodicTransactionRequest);
                periodicTransaction.UserId = userId.Value;
                periodicTransaction.TransactionDate = transactionDate.Value;
                periodicTransaction.EndDate = endDate;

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
