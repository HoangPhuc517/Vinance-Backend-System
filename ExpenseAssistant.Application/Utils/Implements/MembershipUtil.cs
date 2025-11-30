namespace ExpenseAssistant.Application.Utils.Implements
{
    public class MembershipUtil : IMembershipUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MembershipUtil> _logger;
        public MembershipUtil(IUnitOfWork unitOfWork, ILogger<MembershipUtil> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task CheckAndUpdateStatus()
        {
            try
            {
                var now = DateTime.UtcNow;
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
                _logger.LogError(ex, "Failed to Check and Update Membership Status. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
