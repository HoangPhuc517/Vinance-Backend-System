
namespace ExpenseAssistant.Application.Handlers.WalletTypes
{
    public class DeleteWalletTypeCommandHandler : IRequestHandler<DeleteWalletTypeCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteWalletTypeCommandHandler> _logger;
        public DeleteWalletTypeCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteWalletTypeCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task Handle(DeleteWalletTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var wallettype = await _unitOfWork.GetRepository<WalletType>()
                                            .Entities
                                            .FirstOrDefaultAsync(w => w.Id == request.Id
                                                                   && !w.DeletedTime.HasValue,
                                            cancellationToken);
                if (wallettype == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                wallettype.UpdateIsDeleted(true);
                await _unitOfWork.GetRepository<WalletType>().UpdateAsync(wallettype);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while DELETING WalletType.");
                throw;
            }
        }
    }
}
