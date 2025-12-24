namespace ExpenseAssistant.Application.Utils.Implements
{
    public class MembershipUtil : IMembershipUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MembershipUtil> _logger;
        private readonly TimeProvider _timeProvider;
        private readonly IFirebaseService _firebaseService;
        public MembershipUtil(IUnitOfWork unitOfWork, ILogger<MembershipUtil> logger, TimeProvider timeProvider, IFirebaseService firebaseService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _timeProvider = timeProvider;
            _firebaseService = firebaseService;
        }

        public async Task CheckAndUpdateStatus()
        {
            try
            {
                var now = _timeProvider.GetUtcNow();
                var memberships = await _unitOfWork.GetRepository<Membership>()
                    .Entities
                    .Where(s => 
                        s.EndDate.HasValue && 
                        s.EndDate.Value < now && 
                        s.IsActive && 
                        !s.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var member in memberships)
                {
                    member.IsActive = false;
                    var userDevices = await _unitOfWork.GetRepository<UserDevice>()
                        .Entities
                        .Where(s =>
                            s.UserId == member.UserId
                            && !s.DeletedTime.HasValue
                        )
                        .Select(d => d.DeviceToken)
                        .ToListAsync();

                    foreach (var deviceToken in userDevices)
                    {
                        await _firebaseService.SendNotificationAsync(
                            deviceToken,
                            "Gói dịch vụ đã hết hạn",
                            "Gói dịch vụ của bạn đã hết hạn. Vui lòng gia hạn để tiếp tục trải nghiệm dịch vụ của chúng tôi."
                            );
                    }
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Membership Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
