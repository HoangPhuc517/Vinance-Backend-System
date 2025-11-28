namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckSavingGoalTimeJob : IInvocable
    {
        private readonly ILogger<CheckSavingGoalTimeJob> _logger;
        private readonly ISavingGoalUtil _savingGoalUtil;
        private readonly TimeProvider _timeProvider;

        public CheckSavingGoalTimeJob(ILogger<CheckSavingGoalTimeJob> logger, ISavingGoalUtil savingGoalUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _savingGoalUtil = savingGoalUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking savingGoals...");
            await _savingGoalUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Saving goal check done.");
        }
    }
}