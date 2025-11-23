namespace ExpenseAssistant.Tests.Testing.Utils
{
    public class TimeProviderHelper : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public TimeProviderHelper(DateTimeOffset now)
        {
            _now = now;
        }

        public override DateTimeOffset GetUtcNow() => _now;
    }
}
