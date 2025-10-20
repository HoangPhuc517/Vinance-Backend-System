using ExpenseAssistant.Application.Commands.UserDevice;

namespace ExpenseAssistant.Application.Handlers.UserDevices
{
    public class RegisterDeviceTokenCommandHandler : IRequestHandler<RegisterDeviceTokenCommand, Guid>
    {
        private readonly ILogger<RegisterDeviceTokenCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;

        public RegisterDeviceTokenCommandHandler(ILogger<RegisterDeviceTokenCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task<Guid> Handle(RegisterDeviceTokenCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();

            if (userId == null) throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var registerRequest = request.RegisterDeviceTokenRequest;

            var existingToken = await _unitOfWork.GetRepository<UserDevice>().Entities.FirstOrDefaultAsync(s => s.DeviceToken == registerRequest.DeviceToken && !s.DeletedTime.HasValue);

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
                        DeviceType = registerRequest.DeviceType,
                    };
                    await _unitOfWork.GetRepository<UserDevice>().InsertAsync(newToken);
                    result = newToken.Id;
                }

                await _unitOfWork.SaveAsync();
                return result;
            } catch (Exception ex) 
            {
                _logger.LogError(ex.Message, ex);
                throw;
            }
        }
    }
}
