namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckMembershipTimeJob : IInvocable
    {
        private readonly ILogger<CheckMembershipTimeJob> _logger;
        private readonly IMembershipUtil _membershipUtil;
        private readonly TimeProvider _timeProvider;

        public CheckMembershipTimeJob(ILogger<CheckMembershipTimeJob> logger, IMembershipUtil membershipUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _membershipUtil = membershipUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking memberships...");
            await _membershipUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Membership check done.");
        }
    }
}
