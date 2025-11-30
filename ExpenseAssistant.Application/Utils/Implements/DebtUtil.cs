namespace ExpenseAssistant.Application.Utils.Implements
{
    public class DebtUtil : IDebtUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DebtUtil> _logger;
        private readonly IFirebaseService _firebaseService;
        public DebtUtil(IUnitOfWork unitOfWork, ILogger<DebtUtil> logger, IFirebaseService firebaseService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _firebaseService = firebaseService;
        }

        public async Task CheckEstimateDateAndSendNoti()
        {
            try
            {
                var now = DateTime.UtcNow;
                var userDevices = await _unitOfWork.GetRepository<Debt>()
                .Entities
                .Where(s =>
                    s.EstimateDate.HasValue
                    && s.EstimateDate.Value.Date == now.Date
                    && !s.IsPaid
                    && !s.DeletedTime.HasValue
                )
                .Where(s => s.User != null)
                .SelectMany(s => s.User.UserDevices
                    .Select(device => new
                    {
                        Device = device,
                        s.Type,
                        s.Owner
                    })
                )
                .ToListAsync();

                foreach (var item in userDevices)
                {
                    if (item.Type == DebtType.Lend.ToString())
                    {
                        await _firebaseService.SendNotificationAsync(item.Device.DeviceToken, "Nhắc nhở khoản nợ", $"{item.Owner} có khoản nợ chưa trả hết cho bạn. Hay cập nếu bạn quên nhá!");
                    } else
                    {
                        await _firebaseService.SendNotificationAsync(item.Device.DeviceToken, "Nhắc nhở khoản nợ", $"Bạn có khoản nợ chưa trả hết cho {item.Owner}. Hay cập nếu bạn quên nhá!");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Send noti. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
