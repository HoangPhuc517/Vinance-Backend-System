namespace ExpenseAssistant.Tests.Application.Utils
{
    public class SavingGoalUtilTests : BaseTest
    {
        private static SavingGoalUtil CreateUtil(
            DatabaseContext context,
            Mock<IUnitOfWork>? uowMock = null)
        {
            uowMock ??= MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<SavingGoal>())
                .Returns(new GenericRepository<SavingGoal>(context));

            uowMock.Setup(u => u.SaveAsync())
                .Returns(context.SaveChangesAsync());

            var loggerMock = new Mock<ILogger<SavingGoalUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            timeProviderMock.Setup(t => t.GetUtcNow()).Returns(DateTime.UtcNow);
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            return new SavingGoalUtil(uowMock.Object, loggerMock.Object, timeProviderMock.Object, firebaseServiceMock.Object);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldSetUnCompleted_WhenEndDatePassed()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var endedGoal = new SavingGoal
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = SavingGoalStatus.Active.ToString(),
                DeletedTime = null,
                UserId = Guid.NewGuid(),
                SavingTypeId = Guid.NewGuid()
            };

            var validGoal = new SavingGoal
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-2),
                EndDate = DateTime.UtcNow.AddDays(5),
                Status = SavingGoalStatus.Active.ToString(),
                DeletedTime = null,
                UserId = Guid.NewGuid(),
                SavingTypeId = Guid.NewGuid()
            };

            await context.SavingGoals.AddRangeAsync(endedGoal, validGoal);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.CheckAndUpdateStatus();

            // Assert
            var updatedEnded = await context.SavingGoals.FindAsync(endedGoal.Id);
            var updatedValid = await context.SavingGoals.FindAsync(validGoal.Id);

            Assert.Equal(SavingGoalStatus.UnCompleted.ToString(), updatedEnded?.Status);
            Assert.Equal(SavingGoalStatus.Active.ToString(), updatedValid?.Status);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldIgnoreCompletedSavingGoals()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var completed = new SavingGoal
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(5),
                Status = SavingGoalStatus.Completed.ToString(),
                DeletedTime = null,
                UserId = Guid.NewGuid(),
                SavingTypeId = Guid.NewGuid()
            };

            await context.SavingGoals.AddAsync(completed);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.CheckAndUpdateStatus();

            // Assert
            var updated = await context.SavingGoals.FindAsync(completed.Id);
            Assert.Equal(SavingGoalStatus.Completed.ToString(), updated?.Status);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldIgnoreDeletedSavingGoals()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var deleted = new SavingGoal
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Status = SavingGoalStatus.Active.ToString(),
                DeletedTime = DateTime.UtcNow,
                UserId = Guid.NewGuid(),
                SavingTypeId = Guid.NewGuid()
            };

            await context.SavingGoals.AddAsync(deleted);
            await context.SaveChangesAsync();

            var util = CreateUtil(context);

            // Act
            await util.CheckAndUpdateStatus();

            // Assert
            var updated = await context.SavingGoals.FindAsync(deleted.Id);
            Assert.Equal(SavingGoalStatus.Active.ToString(), updated?.Status);
            Assert.NotNull(updated?.DeletedTime);
        }

        [Fact]
        public async Task CheckAndUpdateStatus_ShouldThrowBaseException_WhenDbFails()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            uowMock.Setup(u => u.GetRepository<SavingGoal>())
                .Throws(new Exception("DB Failed"));

            var loggerMock = new Mock<ILogger<SavingGoalUtil>>();
            var timeProviderMock = new Mock<TimeProvider>();
            var firebaseServiceMock = new Mock<IFirebaseService>();
            firebaseServiceMock
                .Setup(f => f.SendNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null))
                .Returns(Task.CompletedTask);

            var util = new SavingGoalUtil(uowMock.Object, loggerMock.Object, timeProviderMock.Object, firebaseServiceMock.Object);

            // Act
            var act = async () => await util.CheckAndUpdateStatus();

            // Assert
            await act.Should().ThrowAsync<BaseException>();
        }
    }
}
