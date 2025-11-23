namespace ExpenseAssistant.Tests.Testing.Factories
{
    public static class AdvertiseFactory
    {
        public static Advertise CreateDefault(string status = null)
        {
            var now = DateTimeOffset.UtcNow;
            return new AdvertiseBuilder()
                .WithTitle("Test Advertise")
                .WithDescription("Test Description")
                .WithImageUrl("https://example.com/image.jpg")
                .WithRedirectUrl("https://example.com")
                .WithStartDate(now)
                .WithEndDate(now.AddDays(30))
                .WithStatus(status ?? AdvertiseStatus.Active.ToString())
                .WithClickCount(0)
                .Build();
        }
    }
}
