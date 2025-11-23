namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckPeriodicTransactionJob : IInvocable
    {
        private readonly ILogger<CheckPeriodicTransactionJob> _logger;
        private readonly IPeriodicTransationUtil _periodicTransactionUtil;
        private readonly TimeProvider _timeProvider;

        public CheckPeriodicTransactionJob(ILogger<CheckPeriodicTransactionJob> logger, IPeriodicTransationUtil periodicTransactionUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _periodicTransactionUtil = periodicTransactionUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 1) return;

            _logger.LogInformation("Checking periodic transactions...");
            await _periodicTransactionUtil.CheckAndCreateTransaction();
            _logger.LogInformation("Periodic transaction check done.");
        }
    }
}
