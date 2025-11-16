namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckPeriodicTransactionJob : IInvocable
    {
        private readonly ILogger<CheckPeriodicTransactionJob> _logger;
        private readonly IPeriodicTransationUtil _periodicTransactionUtil;

        public CheckPeriodicTransactionJob(ILogger<CheckPeriodicTransactionJob> logger, IPeriodicTransationUtil periodicTransactionUtil)
        {
            _logger = logger;
            _periodicTransactionUtil = periodicTransactionUtil;
        }

        public async Task Invoke()
        {
            var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking periodic transactions...");
            await _periodicTransactionUtil.CheckAndCreateTransaction();
            _logger.LogInformation("Periodic transaction check done.");
        }
    }
}
