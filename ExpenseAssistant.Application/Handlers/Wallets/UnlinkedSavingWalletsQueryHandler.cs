
using ExpenseAssistant.Domain.Enums.Wallet;

namespace ExpenseAssistant.Application.Handlers.Wallets
{
    internal class UnlinkedSavingWalletsQueryHandler : IRequestHandler<UnlinkedSavingWalletsQuery, List<WalletResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UnlinkedSavingWalletsQueryHandler> _logger;

        public UnlinkedSavingWalletsQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, IUserContextService userContextService, ILogger<UnlinkedSavingWalletsQueryHandler> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task<List<WalletResponse>> Handle(UnlinkedSavingWalletsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var wallets = await _unitOfWork.GetRepository<Wallet>()
                            .Entities
                            .Include(w => w.WalletType)
                            .Include(w => w.Bank)
                            .Where(w => w.UserId == userId
                                     && !w.DeletedTime.HasValue
                                     && w.WalletType.Code == WalletTypeCodeEnum.SAVINGS.ToString()
                                     && !w.SavingGoals
                                          .Any(s => s.Status == SavingGoalStatus.Active.ToString()))
                            .OrderByDescending(w => w.CreatedTime)
                            .ToListAsync(cancellationToken);

                var result = _mapper.Map<List<WalletResponse>>(wallets);
                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING Unlinked Saving Wallets.");
                throw;
            }
        }
    }
}
