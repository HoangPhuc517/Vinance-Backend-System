namespace ExpenseAssistant.Tests.Application.Utils
{
    public class DebtUtilTests : BaseTest
    {
        private static DebtUtil CreateUtil(
            DatabaseContext context,
            Mock<IUnitOfWork>? uowMock = null,
            Mock<IFirebaseService>? firebaseMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();
            firebaseMock ??= new Mock<IFirebaseService>();

            uowMock.Setup(u => u.GetRepository<Debt>())
                   .Returns(new GenericRepository<Debt>(context));

            var loggerMock = new Mock<ILogger<DebtUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);

            return new DebtUtil(uowMock.Object, loggerMock.Object, firebaseMock.Object, timeProviderMock.Object);
        }

        [Fact]
        public async Task CheckEstimateDateAndSendNoti_ShouldSendNotification_WhenDebtIsDueToday()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var firebaseMock = new Mock<IFirebaseService>();

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();

            user.UserDevices = new List<UserDevice>
            {
                new UserDevice { DeviceToken = "token-123" }
            };

            await context.Users.AddAsync(user);

            var debt1 = DebtFactory.CreateOwe(user);

            debt1.EstimateDate = DateTime.UtcNow;
            debt1.IsPaid = false;
            debt1.DeletedTime = null;
            debt1.Type = DebtType.Lend.ToString();
            debt1.Owner = "Toan";

            var debt2 = DebtFactory.CreateBorrow(user);

            debt2.EstimateDate = DateTime.UtcNow;
            debt2.IsPaid = false;
            debt2.DeletedTime = null;
            debt2.Owner = "Nam";

            await context.Debts.AddRangeAsync(debt1, debt2);
            await context.SaveChangesAsync();

            var util = CreateUtil(context, null, firebaseMock);

            await util.CheckEstimateDateAndSendNoti();

            firebaseMock.Verify(f =>
                f.SendNotificationAsync(
                    "token-123",
                    "Nhắc nhở khoản nợ",
                    $"{debt1.Owner} có khoản nợ chưa trả hết cho bạn. Hay cập nếu bạn quên nhá!", 
                    null),
                Times.Once);

            firebaseMock.Verify(f =>
                f.SendNotificationAsync(
                    "token-123",
                    "Nhắc nhở khoản nợ",
                    $"Bạn có khoản nợ chưa trả hết cho {debt2.Owner}. Hay cập nếu bạn quên nhá!", 
                    null),
                Times.Once);
        }

        [Fact]
        public async Task CheckEstimateDateAndSendNoti_ShouldNotSend_WhenDebtIsPaid()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var firebaseMock = new Mock<IFirebaseService>();

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();

            user.UserDevices = new List<UserDevice>
            {
                new UserDevice { DeviceToken = "token-456" }
            };
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user);

            debt.EstimateDate = DateTime.UtcNow;
            debt.IsPaid = true;
            debt.DeletedTime = null;
            debt.Type = DebtType.Lend.ToString();
            debt.Owner = "Toan";

            await context.Debts.AddAsync(debt);
            await context.SaveChangesAsync();

            var util = CreateUtil(context, null, firebaseMock);

            await util.CheckEstimateDateAndSendNoti();

            firebaseMock.Verify(f =>
                f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null),
                Times.Never);
        }

        [Fact]
        public async Task CheckEstimateDateAndSendNoti_ShouldNotSend_WhenEstimateDateIsNotToday()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var firebaseMock = new Mock<IFirebaseService>();

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();

            user.UserDevices = new List<UserDevice>
            {
                new UserDevice { DeviceToken = "token-789" }
            };

            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateOwe(user);

            debt.EstimateDate = DateTime.UtcNow.AddDays(1);
            debt.IsPaid = false;
            debt.DeletedTime = null;
            debt.Type = DebtType.Lend.ToString();
            debt.Owner = "Minh";

            await context.Debts.AddAsync(debt);
            await context.SaveChangesAsync();

            var util = CreateUtil(context, null, firebaseMock);

            await util.CheckEstimateDateAndSendNoti();

            firebaseMock.Verify(f =>
                f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null),
                Times.Never);
        }

        [Fact]
        public async Task CheckEstimateDateAndSendNoti_ShouldNotSend_WhenDebtIsDeleted()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var firebaseMock = new Mock<IFirebaseService>();

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();

            user.UserDevices = new List<UserDevice>
            {
                new UserDevice { DeviceToken = "token-delete" }
            };

            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateOwe(user);

            debt.EstimateDate = DateTime.UtcNow;
            debt.IsPaid = false;
            debt.DeletedTime = DateTime.UtcNow;
            debt.Type = DebtType.Lend.ToString();
            debt.Owner = "Toan";

            await context.Debts.AddAsync(debt);
            await context.SaveChangesAsync();

            var util = CreateUtil(context, null, firebaseMock);

            await util.CheckEstimateDateAndSendNoti();

            firebaseMock.Verify(f =>
                f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null),
                Times.Never);
        }
    }
}
