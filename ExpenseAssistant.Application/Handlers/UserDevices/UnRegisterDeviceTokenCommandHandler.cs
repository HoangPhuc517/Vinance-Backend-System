using ExpenseAssistant.Application.Commands.UserDevice;
namespace ExpenseAssistant.Application.Handlers.UserDevices
{
    public class UnRegisterDeviceTokenCommandHandler(ILogger<UnRegisterDeviceTokenCommandHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<UnRegisterDeviceTokenCommand, bool>
    {
        private ILogger<UnRegisterDeviceTokenCommandHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(UnRegisterDeviceTokenCommand request, CancellationToken cancellationToken)
        {
            var deviceToken = request.DeviceToken;

            var existingToken = await UnitOfWork.GetRepository<UserDevice>().Entities.FirstOrDefaultAsync(s => s.DeviceToken == deviceToken, cancellationToken);

            try
            {
                if (existingToken != null)
                {
                    await UnitOfWork.GetRepository<UserDevice>().DeleteAsync(existingToken.Id, cancellationToken);
                }
                else
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);
                }

                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to unregister DeviceToken. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
