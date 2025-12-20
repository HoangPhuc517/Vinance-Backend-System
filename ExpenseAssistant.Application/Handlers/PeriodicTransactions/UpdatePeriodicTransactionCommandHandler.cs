namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class UpdatePeriodicTransactionCommandHandler : IRequestHandler<UpdatePeriodicTransactionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdatePeriodicTransactionCommandHandler> _logger;
        private readonly IPeriodicTransationUtil _periodicTransationUtil;
        public UpdatePeriodicTransactionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryUtil, IUserContextService userContextService, ILogger<UpdatePeriodicTransactionCommandHandler> logger, IPeriodicTransationUtil periodicTransationUtil)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryUtil = categoryUtil;
            _userContextService = userContextService;
            _logger = logger;
            _periodicTransationUtil = periodicTransationUtil;
        }
        public async Task Handle(UpdatePeriodicTransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var periodicEntity = await _unitOfWork.GetRepository<PeriodicTransaction>()
                                                .Entities
                                                .FirstOrDefaultAsync(p => p.Id == request.Id
                                                                       && !p.DeletedTime.HasValue,
                                                                    cancellationToken);
                if (periodicEntity == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                var param = request.UpdatePeriodicRequest;

                var startDate = DateTimeHelper.ParseToUtc(param.StartDate);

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

                if (param.CategoryId != periodicEntity.CategoryId)
                {
                    var categories = await _categoryUtil.GetCategoriesByUserIdAsync(userId.Value);
                    if (!categories.Any(c => c.Id == param.CategoryId))
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidCategory);
                    }
                }
                _mapper.Map(param, periodicEntity);
                periodicEntity.TransactionDate = _periodicTransationUtil.CalculateTransactionDateValid(startDate!.Value, periodicEntity);
                periodicEntity.EndDate = endDate;
                periodicEntity.StartDate = startDate!.Value;

                await _unitOfWork.GetRepository<PeriodicTransaction>().UpdateAsync(periodicEntity);
                await _unitOfWork.SaveAsync();

            }   
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING periodic transaction.");
                throw;
            }
        }
    }
}
