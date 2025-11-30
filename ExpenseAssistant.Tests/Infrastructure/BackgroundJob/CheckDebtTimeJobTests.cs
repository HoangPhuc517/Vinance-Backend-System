namespace ExpenseAssistant.Tests.Infrastructure.BackgroundJob
{
    public class CheckDebtTimeJobTests : BaseTest
    {
        [Fact]
        public async Task Invoke_ShouldNotRun_WhenHourNotZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckDebtTimeJob>>();
            var util = MockingHelper.CreateMock<IDebtUtil>();

            // Fake giờ 5h sáng UTC+0 (tương đương 13h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 1, 5, 0, 0, TimeSpan.Zero));

            var job = new CheckDebtTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckEstimateDateAndSendNoti(), Times.Never());
        }

        [Fact]
        public async Task Invoke_ShouldCallUtil_WhenHourIsZero()
        {
            var logger = MockingHelper.CreateMock<ILogger<CheckDebtTimeJob>>();
            var util = MockingHelper.CreateMock<IDebtUtil>();

            // Fake giờ 0h sáng UTC+0 (tương đương 7h giờ VN)
            var fakeTime = new TimeProviderHelper(new DateTimeOffset(2024, 12, 2, 0, 0, 0, TimeSpan.Zero));

            var job = new CheckDebtTimeJob(logger.Object, util.Object, fakeTime);

            await job.Invoke();

            util.VerifyCalled(u => u.CheckEstimateDateAndSendNoti(), Times.Once());
        }
    }
}
