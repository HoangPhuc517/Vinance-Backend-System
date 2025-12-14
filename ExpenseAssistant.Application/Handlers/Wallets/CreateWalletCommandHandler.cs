
namespace ExpenseAssistant.Application.Handlers.Wallets
{
    public class CreateWalletCommandHandler : IRequestHandler<CreateWalletCommand>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _currentUserService;
        private readonly ILogger<CreateWalletCommandHandler> _logger;

        public CreateWalletCommandHandler(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IUserContextService currentUserService,
            ILogger<CreateWalletCommandHandler> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task Handle(CreateWalletCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _currentUserService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                if (request.WalletRequest.BankId.HasValue)
                {
                    var walletExists = await _unitOfWork.GetRepository<Wallet>()
                        .Entities
                        .AnyAsync(w => w.BankId == request.WalletRequest.BankId 
                                    && w.UserId == userId.Value, 
                                  cancellationToken);
                    if (walletExists) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageBankWalletExisted);
                }

                var checkWalletTypeExists = await _unitOfWork.GetRepository<Wallet>()
                                                             .Entities
                                                             .AnyAsync(wt => wt.WalletTypeId == request.WalletRequest.WalletTypeId
                                                                          && wt.UserId == userId
                                                                          && !wt.DeletedTime.HasValue,
                                                                       cancellationToken);
                if (checkWalletTypeExists)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageWalletOfTypeExisted);
                }

                var wallet = _mapper.Map<Wallet>(request.WalletRequest);
                wallet.UserId = userId.Value;

                await _unitOfWork.GetRepository<Wallet>().InsertAsync(wallet);
                await _unitOfWork.SaveAsync();

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while CREATING wallet.");
                throw;
            }
        }
    }
}
