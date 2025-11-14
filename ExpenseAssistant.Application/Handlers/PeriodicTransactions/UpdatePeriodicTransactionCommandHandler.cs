
namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class UpdatePeriodicTransactionCommandHandler : IRequestHandler<UpdatePeriodicTransactionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdatePeriodicTransactionCommandHandler> _logger;
        public UpdatePeriodicTransactionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICategoryUtil categoryUtil, IUserContextService userContextService, ILogger<UpdatePeriodicTransactionCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _categoryUtil = categoryUtil;
            _userContextService = userContextService;
            _logger = logger;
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
                                                            && !p.DeletedTime.HasValue
                                                            && p.Id != request.Id,
                                                            cancellationToken);

                if (dupCheck != null)
                {
                    throw new BaseException(StatusCodes.Status409Conflict, dupCheck.Id.ToString());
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

                periodicEntity.TransactionDate = transactionDate.Value;
                periodicEntity.EndDate = endDate;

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
