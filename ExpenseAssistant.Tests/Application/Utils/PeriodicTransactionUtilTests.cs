namespace ExpenseAssistant.Tests.Application.Utils
{
    public class PeriodicTransactionUtilTests : BaseTest
    {
        [Fact]
        public async Task EndDate_CheckAndCreateTransaction()
        {
            var user = UserFactory.CreateDefault();
            var category = DefaultCategoryFactory.CreateDefault();
            var periodicDaily = PeriodicTransactionFactory.CreateCustomDaily(
                 user: user,
                 categoryId: category.Id,
                 endDate: DateTimeOffset.UtcNow.AddMonths(1),
                 numberOfPeriods: 7,
                 amount: 200000);

            var periodicMonthly = PeriodicTransactionFactory.CreateWithEndDate(user, category.Id, DateTimeOffset.UtcNow.AddMonths(5), 100000);

            var periodicYearly = PeriodicTransactionFactory.CreateCustomYearly(
                user: user,
                categoryId: category.Id,
                 endDate: DateTimeOffset.UtcNow.AddMonths(1),
                numberOfPeriods: 2,
                amount: 300000);
            var unitOfWorkMock = MockingHelper.CreateMock<IUnitOfWork>();

            // Mock repository PeriodicTransaction
            var periodicRepoMock = MockingHelper.CreateMock<IGenericRepository<PeriodicTransaction>>();
            var transactionRepoMock = MockingHelper.CreateMock<IGenericRepository<Transaction>>();
            var eventPublisherMock = MockingHelper.CreateMock<IEventPublisher>();
            var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
            var categoryUtilMock = MockingHelper.CreateMock<ICategoryUtil>();

            var periodicList = new List<PeriodicTransaction> { periodicDaily, periodicMonthly, periodicYearly };

            var periodicMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(periodicList);
            periodicRepoMock.Setup(r => r.Entities).Returns(periodicMockSet.Object);
            unitOfWorkMock.Setup(u => u.GetRepository<PeriodicTransaction>()).Returns(periodicRepoMock.Object);
            unitOfWorkMock.Setup(u => u.GetRepository<Transaction>()).Returns(transactionRepoMock.Object);
            transactionRepoMock.Setup(r => r.InsertAsync(It.IsAny<Transaction>())).Returns(Task.CompletedTask);
            unitOfWorkMock.Setup(u => u.BeginTransaction());
            unitOfWorkMock.Setup(u => u.CommitTransaction());
            unitOfWorkMock.Setup(u => u.RollBack());
            unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            var util = new PeriodicTransationUtil(unitOfWorkMock.Object, CreateLogger<PeriodicTransationUtil>(), timeProviderMock.Object, firebaseServiceMock.Object, eventPublisherMock.Object, balanceUtilMock.Object, categoryUtilMock.Object);

            // Act
            await util.CheckAndCreateTransaction();

            // Assert
            transactionRepoMock.Verify(r => r.InsertAsync(It.IsAny<Transaction>()), Times.Exactly(3));
            Assert.Equal(DateTimeOffset.UtcNow.AddDays(7).Date, periodicList[0].TransactionDate.Date);
            Assert.Equal(DateTimeOffset.UtcNow.AddMonths(1).Date, periodicList[1].TransactionDate.Date);
            Assert.Equal(DateTimeOffset.UtcNow.Date, periodicList[2].TransactionDate.Date);
            Assert.True(periodicList[0].IsActive);
            Assert.True(periodicList[1].IsActive);
            Assert.False(periodicList[2].IsActive);
        }

        [Fact]
        public async Task NumberOfRepetition_CheckAndCreateTransactione()
        {
            var user = UserFactory.CreateDefault();
            var category = DefaultCategoryFactory.CreateDefault();
            var periodicDaily = PeriodicTransactionFactory.CreateCustomDaily(
                user: user,
                categoryId: category.Id,
                numberOfRepetitions: 5,
                numberOfPeriods: 3,
                amount: 200000);

            var periodicMonthly = PeriodicTransactionFactory.CreateWithRepetitions(user, category.Id, 1, 100000);

            var periodicYearly = PeriodicTransactionFactory.CreateCustomYearly(
                user: user,
                categoryId: category.Id,
                numberOfRepetitions: 5,
                numberOfPeriods: 2,
                amount: 300000);

            var unitOfWorkMock = MockingHelper.CreateMock<IUnitOfWork>();

            // Mock repository PeriodicTransaction
            var periodicRepoMock = MockingHelper.CreateMock<IGenericRepository<PeriodicTransaction>>();
            var transactionRepoMock = MockingHelper.CreateMock<IGenericRepository<Transaction>>();
            var eventPublisherMock = MockingHelper.CreateMock<IEventPublisher>();
            var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
            var categoryUtilMock = MockingHelper.CreateMock<ICategoryUtil>();

            var periodicList = new List<PeriodicTransaction> { periodicDaily, periodicMonthly, periodicYearly };

            var periodicMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(periodicList);
            periodicRepoMock.Setup(r => r.Entities).Returns(periodicMockSet.Object);
            unitOfWorkMock.Setup(u => u.GetRepository<PeriodicTransaction>()).Returns(periodicRepoMock.Object);
            unitOfWorkMock.Setup(u => u.GetRepository<Transaction>()).Returns(transactionRepoMock.Object);
            transactionRepoMock.Setup(r => r.InsertAsync(It.IsAny<Transaction>())).Returns(Task.CompletedTask);
            unitOfWorkMock.Setup(u => u.BeginTransaction());
            unitOfWorkMock.Setup(u => u.CommitTransaction());
            unitOfWorkMock.Setup(u => u.RollBack());
            unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            var util = new PeriodicTransationUtil(unitOfWorkMock.Object, CreateLogger<PeriodicTransationUtil>(), timeProviderMock.Object, firebaseServiceMock.Object, eventPublisherMock.Object, balanceUtilMock.Object, categoryUtilMock.Object);

            // Act
            await util.CheckAndCreateTransaction();

            // Assert
            transactionRepoMock.Verify(r => r.InsertAsync(It.IsAny<Transaction>()), Times.Exactly(3));
            Assert.Equal(DateTimeOffset.UtcNow.AddDays(3).Date, periodicList[0].TransactionDate.Date);
            Assert.Equal(1, periodicList[0].CurrentRepetitionCount);
            Assert.Equal(DateTimeOffset.UtcNow.AddMonths(1).Date, periodicList[1].TransactionDate.Date);
            Assert.Equal(1, periodicList[1].CurrentRepetitionCount);
            Assert.Equal(DateTimeOffset.UtcNow.AddYears(2).Date, periodicList[2].TransactionDate.Date);
            Assert.Equal(1, periodicList[2].CurrentRepetitionCount);
            Assert.True(periodicList[0].IsActive);
            Assert.False(periodicList[1].IsActive);
            Assert.True(periodicList[2].IsActive);
        }

        [Fact]
        public async Task Forever_CheckAndCreateTransaction()
        {
            var user = UserFactory.CreateDefault();
            var category = DefaultCategoryFactory.CreateDefault();
            var periodicDaily = PeriodicTransactionFactory.CreateCustomDaily(
                 user: user,
                 categoryId: category.Id,
                 numberOfPeriods: 3,
                 amount: 200000);

            var periodicMonthly = PeriodicTransactionFactory.CreateCustomMonthly(
                user: user,
                categoryId: category.Id,
                numberOfPeriods: 5,
                amount: 300000);

            var periodicYearly = PeriodicTransactionFactory.CreateCustomYearly(
                user: user,
                categoryId: category.Id,
                numberOfPeriods: 2,
                amount: 300000);

            var unitOfWorkMock = MockingHelper.CreateMock<IUnitOfWork>();

            // Mock repository PeriodicTransaction
            var periodicRepoMock = MockingHelper.CreateMock<IGenericRepository<PeriodicTransaction>>();
            var transactionRepoMock = MockingHelper.CreateMock<IGenericRepository<Transaction>>();
            var eventPublisherMock = MockingHelper.CreateMock<IEventPublisher>();
            var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
            var categoryUtilMock = MockingHelper.CreateMock<ICategoryUtil>();

            var periodicList = new List<PeriodicTransaction> { periodicDaily, periodicMonthly, periodicYearly };

            var periodicMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(periodicList);
            periodicRepoMock.Setup(r => r.Entities).Returns(periodicMockSet.Object);
            unitOfWorkMock.Setup(u => u.GetRepository<PeriodicTransaction>()).Returns(periodicRepoMock.Object);
            unitOfWorkMock.Setup(u => u.GetRepository<Transaction>()).Returns(transactionRepoMock.Object);
            transactionRepoMock.Setup(r => r.InsertAsync(It.IsAny<Transaction>())).Returns(Task.CompletedTask);
            unitOfWorkMock.Setup(u => u.BeginTransaction());
            unitOfWorkMock.Setup(u => u.CommitTransaction());
            unitOfWorkMock.Setup(u => u.RollBack());
            unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            var util = new PeriodicTransationUtil(unitOfWorkMock.Object, CreateLogger<PeriodicTransationUtil>(), timeProviderMock.Object, firebaseServiceMock.Object, eventPublisherMock.Object, balanceUtilMock.Object, categoryUtilMock.Object);

            // Act
            await util.CheckAndCreateTransaction();

            // Assert
            transactionRepoMock.Verify(r => r.InsertAsync(It.IsAny<Transaction>()), Times.Exactly(3));
            Assert.Equal(DateTimeOffset.UtcNow.AddDays(3).Date, periodicList[0].TransactionDate.Date);
            Assert.Equal(DateTimeOffset.UtcNow.AddMonths(5).Date, periodicList[1].TransactionDate.Date);
            Assert.Equal(DateTimeOffset.UtcNow.AddYears(2).Date, periodicList[2].TransactionDate.Date);

            Assert.True(periodicList[0].IsActive);
            Assert.True(periodicList[1].IsActive);
            Assert.True(periodicList[2].IsActive);
        }

        [Fact]
        public void GetNextMultiWeeklyDate_ShouldReturnNextDay_InSameWeek()
        {
            // Arrange
            var currentDate = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.FromHours(7)); // Friday
            var dayOfWeeks = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday, DayOfWeek.Sunday };

            // Act
            var result = PeriodicTransationUtil.GetNextMultiWeeklyDate(currentDate, dayOfWeeks, 1);

            // Assert
            Assert.Equal(new DateTimeOffset(2025, 1, 12, 0, 0, 0, TimeSpan.Zero).ToUniversalTime().Date, result.Date);
        }

        [Fact]
        public void GetNextMultiWeeklyDate_ShouldHandleSundayAsNextWeek()
        {
            // Arrange
            var currentDate = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.FromHours(7)); // Friday
            var dayOfWeeks = new List<DayOfWeek> { DayOfWeek.Friday, DayOfWeek.Sunday };

            // Act
            var result = PeriodicTransationUtil.GetNextMultiWeeklyDate(currentDate, dayOfWeeks, 1);

            // Assert: Sunday = 12 Jan 2025
            Assert.Equal(new DateTimeOffset(2025, 1, 12, 0, 0, 0, TimeSpan.Zero).ToUniversalTime().Date, result.Date);
        }

        [Fact]
        public void GetNextMultiWeeklyDate_ShouldJumpCorrectWeeks_WithNumberOfPeriods()
        {
            // Arrange
            var currentDate = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.FromHours(7)); // Friday
            var dayOfWeeks = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday };

            // Act
            var result = PeriodicTransationUtil.GetNextMultiWeeklyDate(currentDate, dayOfWeeks, 2);

            // Friday(10 Jan) → next Monday but +2 weeks
            // 2 weeks = 14 days → 10 Jan + 3 days (next Mon) + 14 days = 27 Jan
            Assert.Equal(new DateTimeOffset(2025, 1, 27, 0, 0, 0, TimeSpan.Zero).ToUniversalTime().Date, result.Date);
        }

        [Fact]
        public void GetNextMultiWeeklyDate_ShouldThrow_WhenDayOfWeeksEmpty()
        {
            var currentDate = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.FromHours(7));

            Assert.Throws<ArgumentException>(() =>
                PeriodicTransationUtil.GetNextMultiWeeklyDate(currentDate, new List<DayOfWeek>(), 1)
            );
        }

        [Fact]
        public void CalculateNextTransactionDate_Weekly_ShouldReturnCorrectNextDate_NotSunday()
        {
            // Arrange
            var now = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.FromHours(7)); // Friday  
            var transaction = new PeriodicTransaction
            {
                TransactionDate = now,
                TypeOfPeriod = TypeOfPeriodEnum.Weekly.ToString(),
                NumberOfPeriods = 1,
                DayOfWeeks = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday, DayOfWeek.Sunday }
            };

            // Act
            var result = PeriodicTransationUtil.CalculateNextTransactionDate(now, transaction);

            // Assert
            Assert.Equal(new DateTimeOffset(2025, 1, 12, 0, 0, 0, TimeSpan.Zero).ToUniversalTime().Date, result.Date); // Sunday
        }

        [Fact]
        public void CalculateNextTransactionDate_Weekly_ShouldReturnCorrectNextDate_Sunday()
        {
            // Arrange
            var now = new DateTimeOffset(2025, 1, 12, 0, 0, 0, TimeSpan.FromHours(7)); // Sunday  
            var transaction = new PeriodicTransaction
            {
                TransactionDate = now,
                TypeOfPeriod = TypeOfPeriodEnum.Weekly.ToString(),
                NumberOfPeriods = 5,
                DayOfWeeks = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday, DayOfWeek.Sunday }
            };

            // Act
            var result = PeriodicTransationUtil.CalculateNextTransactionDate(now, transaction);

            // Assert
            Assert.Equal(new DateTimeOffset(2025, 2, 17, 0, 0, 0, TimeSpan.Zero).ToUniversalTime().Date, result.Date); // Monday
        }
    }
}
