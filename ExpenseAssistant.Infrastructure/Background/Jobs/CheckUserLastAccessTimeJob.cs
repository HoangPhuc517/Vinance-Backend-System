namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckUserLastAccessTimeJob : IInvocable
    {
        private readonly ILogger<CheckUserLastAccessTimeJob> _logger;
        private readonly IUserUtil _userUtil;
        private readonly TimeProvider _timeProvider;

        public CheckUserLastAccessTimeJob(ILogger<CheckUserLastAccessTimeJob> logger, IUserUtil userUtil, TimeProvider timeProvider)
        {
            _logger = logger;
            _userUtil = userUtil;
            _timeProvider = timeProvider;
        }

        public async Task Invoke()
        {
            var vnNow = _timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking user last access time...");
            await _userUtil.CheckUserLastAccessTime();
            _logger.LogInformation("user last access time check done.");
        }
    }
}
