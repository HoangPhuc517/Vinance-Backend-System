
namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class DeletePeriodicTransactionCommandHandler : IRequestHandler<DeletePeriodicTransactionCommand>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<DeletePeriodicTransactionCommandHandler> _logger;
        public DeletePeriodicTransactionCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, ILogger<DeletePeriodicTransactionCommandHandler> logger, IMapper mapper, ICategoryUtil categoryUtil)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
            _mapper = mapper;
            _categoryUtil = categoryUtil;
        }
        public async Task Handle(DeletePeriodicTransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var periodicTransaction = await _unitOfWork.GetRepository<PeriodicTransaction>()
                                                           .Entities
                                                           .FirstOrDefaultAsync
                                                           ( 
                                                            pt => pt.Id == request.Id 
                                                            && pt.UserId == userId 
                                                            && !pt.DeletedTime.HasValue
                                                           );
                if (periodicTransaction == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                await _unitOfWork.GetRepository<PeriodicTransaction>().DeleteAsync(request.Id);
                await _unitOfWork.SaveAsync();

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while DELETING periodic transaction.");
                throw;
            }
        }
    }
}
