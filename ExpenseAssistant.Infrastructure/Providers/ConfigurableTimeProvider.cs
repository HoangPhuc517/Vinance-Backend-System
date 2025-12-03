using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace ExpenseAssistant.Infrastructure.Providers
{
    public class ConfigurableTimeProvider : TimeProvider
    {
        private readonly IConfiguration _configuration;

        public ConfigurableTimeProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public override DateTimeOffset GetUtcNow()
        {
            var fakeTime = _configuration["FakeTime"];

            if (!string.IsNullOrWhiteSpace(fakeTime)
                && DateTimeOffset.TryParse(
            fakeTime,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var parsed))
            {
                return parsed;
            }

            return DateTimeOffset.UtcNow;
        }
    }

}