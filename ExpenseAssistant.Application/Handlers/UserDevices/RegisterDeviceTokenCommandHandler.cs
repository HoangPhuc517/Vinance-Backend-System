using ExpenseAssistant.Application.Commands.UserDevice;

namespace ExpenseAssistant.Application.Handlers.UserDevices
{
    public class RegisterDeviceTokenCommandHandler(ILogger<RegisterDeviceTokenCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService) : IRequestHandler<RegisterDeviceTokenCommand, Guid>
    {
        private ILogger<RegisterDeviceTokenCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<Guid> Handle(RegisterDeviceTokenCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var registerRequest = request.RegisterDeviceTokenRequest;

            try
            {
                var existingToken = await UnitOfWork.GetRepository<UserDevice>()
                    .Entities
                    .FirstOrDefaultAsync(ud => ud.DeviceToken == registerRequest.DeviceToken, cancellationToken);

                if (existingToken != null)
                {
                    await UnitOfWork.GetRepository<UserDevice>().DeleteAsync(existingToken.Id, cancellationToken);
                    await UnitOfWork.SaveAsync();
                }

                var newToken = new UserDevice
                {
                    UserId = userId.Value,
                    DeviceToken = registerRequest.DeviceToken,
                    DeviceType = registerRequest.DeviceType ?? string.Empty,
                    IsActive = true,
                };

                await UnitOfWork.GetRepository<UserDevice>().InsertAsync(newToken);

                await UnitOfWork.SaveAsync();
                return newToken.Id;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to register DeviceToken. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
