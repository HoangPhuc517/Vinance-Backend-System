namespace ExpenseAssistant.Application.Utils.Implements
{
    public class MembershipUtil : IMembershipUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MembershipUtil> _logger;
        private readonly TimeProvider _timeProvider;
        public MembershipUtil(IUnitOfWork unitOfWork, ILogger<MembershipUtil> logger, TimeProvider timeProvider)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public async Task CheckAndUpdateStatus()
        {
            try
            {
                var now = _timeProvider.GetUtcNow();
                var memberships = await _unitOfWork.GetRepository<Membership>()
                    .Entities
                    .Where(s => s.EndDate.HasValue && s.EndDate.Value < now && s.IsActive && !s.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var member in memberships)
                {
                    member.IsActive = false;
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
