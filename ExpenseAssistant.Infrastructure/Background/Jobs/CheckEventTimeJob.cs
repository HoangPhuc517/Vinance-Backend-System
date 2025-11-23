namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckEventTimeJob : IInvocable
    {
        private readonly ILogger<CheckEventTimeJob> _logger;
        private readonly IEventUtil _eventUtil;
        private readonly TimeProvider _timeProvider;

        public CheckEventTimeJob(ILogger<CheckEventTimeJob> logger, IEventUtil eventUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _eventUtil = eventUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking events...");
            await _eventUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Event check done.");
        }
    }
}
