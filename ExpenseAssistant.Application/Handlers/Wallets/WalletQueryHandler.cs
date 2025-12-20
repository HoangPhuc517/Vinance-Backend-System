namespace ExpenseAssistant.Application.Handlers.Wallets
{
    public class WalletQueryHandler : IRequestHandler<WalletQuery, List<WalletResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<WalletQueryHandler> _logger;
        private readonly IUserContextService _userContextService;

        public WalletQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<WalletQueryHandler> logger, IUserContextService userContextService)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userContextService = userContextService;
        }

        public async Task<List<WalletResponse>> Handle(WalletQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var param = request.Request;

                var wallets = await _unitOfWork.GetRepository<Wallet>()
                                         .Entities
                                         .Where(w => w.UserId == userId
                                                  && !w.DeletedTime.HasValue
                                                  && (param.Id == null || param.Id == w.Id)
                                                  && (param.Name == null || w.Name.Contains(param.Name))
                                                  && (param.Code == null || w.WalletType.Code == param.Code))
                                         .Include(w => w.WalletType)
                                         .Include(w => w.Bank)
                                         .ToListAsync(cancellationToken);

                if (param.SortByCreatedTimeDesc)
                {
                    wallets = wallets.OrderByDescending(w => w.CreatedTime).ToList();
                }
                else
                {
                    wallets = wallets.OrderBy(w => w.CreatedTime).ToList();
                }

                var walletResponses = _mapper.Map<List<WalletResponse>>(wallets);

                return walletResponses;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING Wallets.");
                throw;
            }
        }
    }
}
