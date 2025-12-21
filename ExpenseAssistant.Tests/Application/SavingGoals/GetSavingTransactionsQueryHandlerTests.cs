using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class GetSavingTransactionsQueryHandlerTests : BaseTest
	{
		private GetSavingTransactionsQueryHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();

			var logger = LoggerFactory.CreateLogger<GetSavingTransactionsQueryHandler>();

			return new GetSavingTransactionsQueryHandler(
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
			var filter = new GetSavingTransactionsRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new GetSavingTransactionsQuery(Guid.NewGuid(), filter);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Không tìm thấy phần tiết kiệm này của bạn", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldReturnEmptyList_WhenNoTransactionsExist()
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

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetSavingTransactionsRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new GetSavingTransactionsQuery(savingGoal.Id, filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Empty(result.Items);
		}

		[Fact]
		public async Task Handle_ShouldReturnTransactions_WhenTransactionsExist()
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
				Amount = 200000,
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
			var filter = new GetSavingTransactionsRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new GetSavingTransactionsQuery(savingGoal.Id, filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(2, result.Items.Count);
		}

		[Fact]
		public async Task Handle_ShouldFilterByDateRange_WhenDatesAreProvided()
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
				CreatedTime = DateTimeOffset.UtcNow.AddDays(-5)
			};

			var transaction2 = new Transaction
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
			await Context.Transactions.AddRangeAsync(transaction1, transaction2);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetSavingTransactionsRequest
			{
				PageIndex = 1,
				PageSize = 10,
				FromDate = DateTimeOffset.UtcNow.AddDays(-3).ToString("dd/MM/yyyy"),
				ToDate = DateTimeOffset.UtcNow.ToString("dd/MM/yyyy")
			};
			var query = new GetSavingTransactionsQuery(savingGoal.Id, filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Single(result.Items);
			Assert.Equal(transaction2.Id, result.Items[0].Id);
		}
	}
}

