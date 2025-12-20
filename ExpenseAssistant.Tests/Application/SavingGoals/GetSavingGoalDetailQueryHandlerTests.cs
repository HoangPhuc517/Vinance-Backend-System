using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class GetSavingGoalDetailQueryHandlerTests : BaseTest
	{
		private GetSavingGoalDetailQueryHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();

			var logger = LoggerFactory.CreateLogger<GetSavingGoalDetailQueryHandler>();

			return new GetSavingGoalDetailQueryHandler(
				Mapper,
				UnitOfWork,
				logger,
				userContextServiceMock.Object);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSavingGoalNotFound()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GetSavingGoalDetailQuery(Guid.NewGuid());

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Không tìm thấy mục tiết kiệm của bạn", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldReturnDetail_WhenSavingGoalExists()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var savingCategory = new DefaultCategory
			{
				Id = Guid.NewGuid(),
				Type = CategoryType.TransferSaving.ToString()
			};

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				AmountAvailable = 500000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30),
				Note = "Test note"
			};

			var transaction1 = new Transaction
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingGoalId = savingGoal.Id,
				CategoryId = savingCategory.Id,
				Amount = 200000,
				TransactionDate = DateTimeOffset.UtcNow,
				CreatedTime = DateTimeOffset.UtcNow.AddDays(-2)
			};

			var transaction2 = new Transaction
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingGoalId = savingGoal.Id,
				CategoryId = savingCategory.Id,
				Amount = 300000,
				TransactionDate = DateTimeOffset.UtcNow,
				CreatedTime = DateTimeOffset.UtcNow.AddDays(-1)
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.DefaultCategories.AddAsync(savingCategory);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.Transactions.AddRangeAsync(transaction1, transaction2);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GetSavingGoalDetailQuery(savingGoal.Id);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.NotNull(result.Sumaries);
			Assert.NotNull(result.Statistic);
			Assert.Equal(savingGoal.Id, result.Sumaries.Id);
			Assert.Equal(1000000, result.Sumaries.TargetAmount);
			Assert.Equal(500000, result.Sumaries.AmountAvailable);
		}

		[Fact]
		public async Task Handle_ShouldCalculateSavingToday_WhenTransactionsExist()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var savingCategory = new DefaultCategory
			{
				Id = Guid.NewGuid(),
				Type = CategoryType.TransferSaving.ToString()
			};

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				AmountAvailable = 500000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};

			var todayTransaction = new Transaction
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingGoalId = savingGoal.Id,
				CategoryId = savingCategory.Id,
				Amount = 100000,
				TransactionDate = DateTimeOffset.UtcNow,
				CreatedTime = DateTimeOffset.UtcNow
			};

			var yesterdayTransaction = new Transaction
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingGoalId = savingGoal.Id,
				CategoryId = savingCategory.Id,
				Amount = 200000,
				TransactionDate = DateTimeOffset.UtcNow,
				CreatedTime = DateTimeOffset.UtcNow.AddDays(-1)
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.DefaultCategories.AddAsync(savingCategory);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.Transactions.AddRangeAsync(todayTransaction, yesterdayTransaction);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GetSavingGoalDetailQuery(savingGoal.Id);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.NotNull(result.Sumaries);
			Assert.Equal(100000, result.Sumaries.SavingToday);
		}

		[Fact]
		public async Task Handle_ShouldCalculateMaxAmount_WhenTransactionsExist()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var savingCategory = new DefaultCategory
			{
				Id = Guid.NewGuid(),
				Type = CategoryType.TransferSaving.ToString()
			};

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				AmountAvailable = 500000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};

			var transaction1 = new Transaction
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingGoalId = savingGoal.Id,
				CategoryId = savingCategory.Id,
				Amount = 100000,
				TransactionDate = DateTimeOffset.UtcNow,
				CreatedTime = DateTimeOffset.UtcNow.AddDays(-2)
			};

			var transaction2 = new Transaction
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingGoalId = savingGoal.Id,
				CategoryId = savingCategory.Id,
				Amount = 500000,
				TransactionDate = DateTimeOffset.UtcNow,
				CreatedTime = DateTimeOffset.UtcNow.AddDays(-1)
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.DefaultCategories.AddAsync(savingCategory);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.Transactions.AddRangeAsync(transaction1, transaction2);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GetSavingGoalDetailQuery(savingGoal.Id);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.NotNull(result.Statistic);
			Assert.True(result.Statistic.MaxAmount >= 500000);
		}
	}
}

