
namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class PeriodicTransactionDetailQueryHandler : IRequestHandler<PeriodicTransactionDetailQuery, PeriodicTransactionResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PeriodicTransactionDetailQueryHandler> _logger;
        public PeriodicTransactionDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<PeriodicTransactionDetailQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PeriodicTransactionResponse> Handle(PeriodicTransactionDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var periodicTransaction = await _unitOfWork.GetRepository<PeriodicTransaction>()
                                                     .FirstOrDefaultWithIncludesAsync(_ => _.Id == request.Id
                                                                                        && !_.DeletedTime.HasValue);
                if (periodicTransaction == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                var response = _mapper.Map<PeriodicTransactionResponse>(periodicTransaction);
                return response;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING periodic detail transactions.");
                throw;
            }
        }
    }
}
