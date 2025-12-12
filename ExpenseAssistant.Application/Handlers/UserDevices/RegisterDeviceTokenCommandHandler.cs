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

            var existingToken = await UnitOfWork.GetRepository<UserDevice>().Entities
                .FirstOrDefaultAsync(s => 
                    s.DeviceToken == registerRequest.DeviceToken && 
                    !s.DeletedTime.HasValue, cancellationToken);

            try
            {
                Guid result;
                if (existingToken != null)
                {
                    // Cập nhật thời gian nếu token đã tồn tại
                    existingToken.UpdateModifiedProperties(null, userId.ToString());
                    existingToken.IsActive = true;
                    result = existingToken.Id;
                }
                else
                {
                    // Tạo mới nếu là token mới
                    var newToken = new UserDevice
                    {
                        UserId = userId.Value,
                        DeviceToken = registerRequest.DeviceToken,
                        DeviceType = registerRequest.DeviceType ?? string.Empty,
                    };
                    await UnitOfWork.GetRepository<UserDevice>().InsertAsync(newToken);
                    result = newToken.Id;
                }

                await UnitOfWork.SaveAsync();
                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to register DeviceToken. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
