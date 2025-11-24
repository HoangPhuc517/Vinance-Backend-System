namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckBudgetTimeJob : IInvocable
    {
        private readonly ILogger<CheckBudgetTimeJob> _logger;
        private readonly IBudgetUtil _budgetUtil;
        private readonly TimeProvider _timeProvider;

        public CheckBudgetTimeJob(ILogger<CheckBudgetTimeJob> logger, IBudgetUtil budgetUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _budgetUtil = budgetUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking budgets...");
            await _budgetUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Budget check done.");
        }
    }
}
