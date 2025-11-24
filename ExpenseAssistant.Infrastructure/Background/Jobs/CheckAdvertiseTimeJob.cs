namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckAdvertiseTimeJob : IInvocable
    {
        private readonly ILogger<CheckAdvertiseTimeJob> _logger;
        private readonly IAdvertiseUtil _advertiseUtil;
        private readonly TimeProvider _timeProvider;

        public CheckAdvertiseTimeJob(ILogger<CheckAdvertiseTimeJob> logger, IAdvertiseUtil advertiseUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _advertiseUtil = advertiseUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking advertises...");
            await _advertiseUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Advertise check done.");
        }
    }
}
