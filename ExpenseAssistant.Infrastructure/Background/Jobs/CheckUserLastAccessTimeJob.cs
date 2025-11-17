namespace ExpenseAssistant.Infrastructure.Background.Jobs
{
    public class CheckUserLastAccessTimeJob : IInvocable
    {
        private readonly ILogger<CheckUserLastAccessTimeJob> _logger;
        private readonly IUserUtil _userUtil;

        public CheckUserLastAccessTimeJob(ILogger<CheckUserLastAccessTimeJob> logger, IUserUtil userUtil)
        {
            _logger = logger;
            _userUtil = userUtil;
        }

        public async Task Invoke()
        {
            var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));

            if (vnNow.Hour != 0) return;

            _logger.LogInformation("Checking user last access time...");
            await _userUtil.CheckUserLastAccessTime();
            _logger.LogInformation("user last access time check done.");
        }
    }
}
