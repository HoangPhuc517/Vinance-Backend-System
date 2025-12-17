
using ExpenseAssistant.Domain.Enums.Wallet;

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

                var IsNameExists = await _unitOfWork.GetRepository<Wallet>()
                                             .Entities
                                             .AnyAsync(w => w.Name.ToLower() == request.WalletRequest.Name.ToLower()
                                                          && w.UserId == userId
                                                          && !w.DeletedTime.HasValue,
                                                       cancellationToken);

                if (IsNameExists)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageWalletNameExisted);
                }
                var bank = await _unitOfWork.GetRepository<Bank>()
                    .Entities
                    .Include(_ => _.Wallet)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == request.WalletRequest.BankId
                                && !w.DeletedTime.HasValue,
                              cancellationToken);
                if (bank is null || bank.Wallet != null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageBankWalletExisted);

                var walletType = await _unitOfWork.GetRepository<WalletType>()
                    .Entities
                    .AsNoTracking()
                    .FirstOrDefaultAsync(wt => wt.Id == request.WalletRequest.WalletTypeId
                                            && !wt.DeletedTime.HasValue,
                                          cancellationToken);
                if (walletType == null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidWalletType);

                if (walletType.Code == WalletTypeCodeEnum.CASH.ToString()) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotCreateCashWallet);

                var wallet = _mapper.Map<Wallet>(request.WalletRequest);
                wallet.UserId = userId.Value;
                wallet.Balance = bank.Accumulated;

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
