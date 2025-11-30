namespace ExpenseAssistant.Tests.Infrastructure.BackgroundJob
{
    public class CheckMembershipTimeJobTests : BaseTest
    {
        [Fact]
        public async Task Invoke_ShouldNotRun_WhenHourNotZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckMembershipTimeJob>>();
            var util = MockingHelper.CreateMock<IMembershipUtil>();

            // Fake giờ 5h sáng UTC+0 (tương đương 13h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 5, 0, 0, TimeSpan.Zero));

            var job = new CheckMembershipTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckAndUpdateStatus(), Times.Never());
        }

        [Fact]
        public async Task Invoke_ShouldCallUtil_WhenHourIsZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckMembershipTimeJob>>();
            var util = MockingHelper.CreateMock<IMembershipUtil>();

            // Fake giờ 18h tối UTC+0 (tương đương 1h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 17, 0, 0, TimeSpan.Zero));

            var job = new CheckMembershipTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckAndUpdateStatus(), Times.Once());
        }
    }
}
