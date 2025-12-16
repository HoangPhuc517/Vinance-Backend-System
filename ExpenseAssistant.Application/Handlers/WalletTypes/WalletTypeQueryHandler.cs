
namespace ExpenseAssistant.Application.Handlers.WalletTypes
{
    public class WalletTypeQueryHandler : IRequestHandler<WalletTypeQuery, List<WalletTypeResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<WalletTypeQueryHandler> _logger;

        public WalletTypeQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<WalletTypeQueryHandler> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<WalletTypeResponse>> Handle(WalletTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var walletTypes = await _unitOfWork.GetRepository<WalletType>()
                                                   .Entities
                                                   .Where(_ => !_.DeletedTime.HasValue &&
                                                               (request.Code == null || _.Code == request.Code))
                                                   .AsNoTracking()
                                                   .ToListAsync(cancellationToken);


                var walletTypeResponses = _mapper.Map<List<WalletTypeResponse>>(walletTypes);

                return walletTypeResponses;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING WalletTypes.");
                throw;
            }
        }
    }
}
