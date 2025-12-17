
namespace ExpenseAssistant.Application.Handlers.Wallets
{
    public class UpdateWalletCommandHandler : IRequestHandler<UpdateWalletCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _currentUserService;
        private readonly ILogger<UpdateWalletCommandHandler> _logger;

        public UpdateWalletCommandHandler(IUnitOfWork unitOfWork, IUserContextService currentUserService, ILogger<UpdateWalletCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task Handle(UpdateWalletCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _currentUserService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var wallet = await _unitOfWork.GetRepository<Wallet>()
                                              .Entities
                                              .FirstOrDefaultAsync(w => w.Id == request.Id 
                                                                     && w.UserId == userId
                                                                     && !w.DeletedTime.HasValue,
                                                                    cancellationToken);
                if (wallet == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                if (request.WalletRequest.BankId.HasValue && request.WalletRequest.BankId != wallet.BankId)
                {
                    var walletExists = await _unitOfWork.GetRepository<Wallet>()
                                                        .Entities
                                                        .AsNoTracking()
                                                        .AnyAsync(w => w.BankId == request.WalletRequest.BankId
                                                                    && w.UserId == userId.Value
                                                                    && w.Id != wallet.Id
                                                                    && !w.DeletedTime.HasValue,
                                                                cancellationToken);

                    if (walletExists) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageBankWalletExisted);
                }
                
                if (wallet.BankId.HasValue && request.WalletRequest.BankId == null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotRemoveBankFromWallet);
                }

                wallet.WalletTypeId = request.WalletRequest.WalletTypeId;
                wallet.BankId = request.WalletRequest.BankId;
                wallet.Name = request.WalletRequest.Name;

                if (request.WalletRequest.Balance.HasValue)
                {
                    wallet.Balance = request.WalletRequest.Balance.Value;
                }

                wallet.UpdateModifiedProperties(null, null);

                await _unitOfWork.GetRepository<Wallet>().UpdateAsync(wallet);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING Wallet.");
                throw;
            }
        }
    }
}
