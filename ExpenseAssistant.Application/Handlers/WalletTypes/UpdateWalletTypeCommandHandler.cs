
namespace ExpenseAssistant.Application.Handlers.WalletTypes
{
    public class UpdateWalletTypeCommandHandler : IRequestHandler<UpdateWalletTypeCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UpdateWalletTypeCommandHandler> _logger;

        public UpdateWalletTypeCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, ILogger<UpdateWalletTypeCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task Handle(UpdateWalletTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }
                var walletType = await _unitOfWork.GetRepository<WalletType>()
                                    .Entities
                                    .FirstOrDefaultAsync(w => w.Id == request.Id
                                                           && !w.DeletedTime.HasValue);
                if (walletType == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                if (request.WalletTypeRequest.Name != walletType.Name)
                {
                    var checkExisting = await _unitOfWork.GetRepository<WalletType>()
                        .Entities
                        .AnyAsync(wt => wt.Name.ToLower() == request.WalletTypeRequest.Name.ToLower()
                                     && !wt.DeletedTime.HasValue
                                     && wt.Id != request.Id
                                     , cancellationToken);
                    if (checkExisting)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageWalletTypeNameExisted);
                    }
                }

                walletType.Name = request.WalletTypeRequest.Name;
                walletType.Description = request.WalletTypeRequest.Description;
                walletType.Icon = request.WalletTypeRequest.Icon;
                walletType.Code = request.WalletTypeRequest.Code;

                walletType.UpdateModifiedProperties(null, null);

                await _unitOfWork.GetRepository<WalletType>().UpdateAsync(walletType);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING WalletType.");
                throw;
            }
        }
    }
}
