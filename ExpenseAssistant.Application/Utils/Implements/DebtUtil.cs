namespace ExpenseAssistant.Application.Utils.Implements
{
    public class DebtUtil : IDebtUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DebtUtil> _logger;
        private readonly IFirebaseService _firebaseService;
        private readonly TimeProvider _timeProvider;
        public DebtUtil(IUnitOfWork unitOfWork, ILogger<DebtUtil> logger, IFirebaseService firebaseService, TimeProvider timeProvider)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _firebaseService = firebaseService;
            _timeProvider = timeProvider;
        }

        public async Task CheckEstimateDateAndSendNoti()
        {
            try
            {
                var now = _timeProvider.GetUtcNow();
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
                        s.Owner,
                        s.Id
                    })
                )
                .ToListAsync();

                foreach (var item in userDevices)
                {
                    if (item.Type == DebtType.Lend.ToString())
                    {
                        await _firebaseService.SendNotificationAsync(
                            item.Device.DeviceToken, 
                            "Nhắc nhở khoản nợ", 
                            $"{item.Owner} có khoản nợ chưa trả hết cho bạn. Hay cập nhập nếu bạn quên nhá!",
                            new Dictionary<string, string>
                            {
                                ["debtId"] = item.Id.ToString()
                            });
                    } else
                    {
                        await _firebaseService.SendNotificationAsync(
                            item.Device.DeviceToken, 
                            "Nhắc nhở khoản nợ", 
                            $"Bạn có khoản nợ chưa trả hết cho {item.Owner}. Hay cập nhập nếu bạn quên nhá!",
                            new Dictionary<string, string>
                            {
                                ["debtId"] = item.Id.ToString()
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Send noti. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
