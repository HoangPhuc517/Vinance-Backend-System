using ExpenseAssistant.Application.Commands.UserDevice;
namespace ExpenseAssistant.Application.Handlers.UserDevices
{
    public class UnRegisterDeviceTokenCommandHandler : IRequestHandler<UnRegisterDeviceTokenCommand, bool>
    {
        private readonly ILogger<UnRegisterDeviceTokenCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public UnRegisterDeviceTokenCommandHandler(ILogger<UnRegisterDeviceTokenCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UnRegisterDeviceTokenCommand request, CancellationToken cancellationToken)
        {
            var deviceToken = request.DeviceToken;

            var existingToken = await _unitOfWork.GetRepository<UserDevice>().Entities.FirstOrDefaultAsync(s => s.DeviceToken == deviceToken && !s.DeletedTime.HasValue);

            if (existingToken != null)
            {
                existingToken.IsActive = true;
            }
            else
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);
            }

            try
            {
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
                throw;
            }
        }
    }
}
