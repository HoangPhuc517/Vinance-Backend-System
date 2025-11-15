namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckEventTimeJob : IInvocable
    {
        private readonly ILogger<CheckEventTimeJob> _logger;
        private readonly IEventUtil _eventUtil;

        public CheckEventTimeJob(ILogger<CheckEventTimeJob> logger, IEventUtil eventUtil)
        {
            _logger = logger;
            _eventUtil = eventUtil;
        }

        public async Task Invoke()
        {
            var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking events...");
            await _eventUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Event check done.");
        }
    }
}
