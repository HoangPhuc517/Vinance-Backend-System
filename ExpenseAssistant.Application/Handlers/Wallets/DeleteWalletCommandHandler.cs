namespace ExpenseAssistant.Application.Handlers.Wallets
{
    public class DeleteWalletCommandHandler : IRequestHandler<DeleteWalletCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContext;
        private readonly ILogger<DeleteWalletCommandHandler> _logger;

        public DeleteWalletCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContext, ILogger<DeleteWalletCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userContext = userContext;
            _logger = logger;
        }

        public async Task Handle(DeleteWalletCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContext.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }
                var wallets = await _unitOfWork.GetRepository<Wallet>()
                                         .Entities
                                         .Include(_ => _.WalletType)
                                         .FirstOrDefaultAsync(w => w.Id == request.WalletId
                                                                && w.UserId == userId, 
                                                             cancellationToken);
                if (wallets == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var IsWalletInSavingExists = await _unitOfWork.GetRepository<SavingGoal>()
                                .Entities
                                .AsNoTracking()
                                .AnyAsync(s => s.WalletId == request.WalletId
                                                       && s.Status == SavingGoalStatus.Active.ToString(),
                                                    cancellationToken);

                if (IsWalletInSavingExists)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageWalletInSavingGoal);
                }

                if (wallets.WalletType.Code == WalletTypeCodeEnum.CASH.ToString())
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotDeleteCashWallet);
                }

                wallets.UpdateIsDeleted(true);
                wallets.BankId = null;
                await _unitOfWork.GetRepository<Wallet>().UpdateAsync(wallets);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while DELETING Wallet.");
                throw;
            }
        }
    }
}
