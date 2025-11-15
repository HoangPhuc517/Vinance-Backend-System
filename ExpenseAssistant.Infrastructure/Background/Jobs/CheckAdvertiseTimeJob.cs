namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckAdvertiseTimeJob : IInvocable
    {
        private readonly ILogger<CheckAdvertiseTimeJob> _logger;
        private readonly IAdvertiseUtil _advertiseUtil;

        public CheckAdvertiseTimeJob(ILogger<CheckAdvertiseTimeJob> logger, IAdvertiseUtil advertiseUtil)
        {
            _logger = logger;
            _advertiseUtil = advertiseUtil;
        }

        public async Task Invoke()
        {
            var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking advertises...");
            await _advertiseUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Advertise check done.");
        }
    }
}
