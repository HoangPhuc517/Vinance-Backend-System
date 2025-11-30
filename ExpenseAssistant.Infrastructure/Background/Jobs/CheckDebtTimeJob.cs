namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckDebtTimeJob : IInvocable
    {
        private readonly ILogger<CheckDebtTimeJob> _logger;
        private readonly IDebtUtil _debtUtil;
        private readonly TimeProvider _timeProvider;

        public CheckDebtTimeJob(ILogger<CheckDebtTimeJob> logger, IDebtUtil debtUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _debtUtil = debtUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 7) return;

            _logger.LogInformation("Checking debts...");
            await _debtUtil.CheckEstimateDateAndSendNoti();
            _logger.LogInformation("Debt check done.");
        }
    }
}
