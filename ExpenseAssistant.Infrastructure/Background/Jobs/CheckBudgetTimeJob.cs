
namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckBudgetTimeJob : IInvocable
    {
        private readonly ILogger<CheckBudgetTimeJob> _logger;
        private readonly IBudgetUtil _budgetUtil;

        public CheckBudgetTimeJob(ILogger<CheckBudgetTimeJob> logger, IBudgetUtil budgetUtil)
        {
            _logger = logger;
            _budgetUtil = budgetUtil;
        }

        public async Task Invoke()
        {
            var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking budgets...");
            await _budgetUtil.CheckAndUpdateStatus();
            _logger.LogInformation("Budget check done.");
        }
    }
}
