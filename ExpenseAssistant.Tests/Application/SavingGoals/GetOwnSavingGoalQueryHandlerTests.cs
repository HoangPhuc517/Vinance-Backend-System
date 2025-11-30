using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;
using ExpenseAssistant.Application.DTOs.Commons;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class GetOwnSavingGoalQueryHandlerTests : BaseTest
	{
		private GetOwnSavingGoalQueryHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();

			var logger = LoggerFactory.CreateLogger<GetOwnSavingGoalQueryHandler>();

			return new GetOwnSavingGoalQueryHandler(
				Mapper,
				UnitOfWork,
				logger,
				userContextServiceMock.Object);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserHasNoBankAccount()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetOwnSavingGoalRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new GetOwnSavingGoalQuery(filter);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Vui lòng liên kết tài khoản ngân hàng.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldReturnEmptyList_WhenNoSavingGoalsExist()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankName = "Test Bank",
				BankNumber = "1234567890"
			};

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetOwnSavingGoalRequest
			{
				PageIndex = 1,
				PageSize = 10
			};
			var query = new GetOwnSavingGoalQuery(filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Empty(result.Items);
		}

		[Fact]
		public async Task Handle_ShouldReturnOnlyCurrentGoals_WhenTimeTypeIsCurrent()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankName = "Test Bank",
				BankNumber = "1234567890"
			};

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var currentGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(-10),
				EndDate = DateTimeOffset.UtcNow.AddDays(20),
				Status = SavingGoalStatus.Active.ToString()
			};

			var pastGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(-30),
				EndDate = DateTimeOffset.UtcNow.AddDays(-1),
				Status = SavingGoalStatus.Active.ToString()
			};

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SavingGoals.AddRangeAsync(currentGoal, pastGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetOwnSavingGoalRequest
			{
				PageIndex = 1,
				PageSize = 10,
				TimeType = TimeType.Current
			};
			var query = new GetOwnSavingGoalQuery(filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Single(result.Items);
			Assert.Equal(currentGoal.Id, result.Items[0].Id);
		}

		[Fact]
		public async Task Handle_ShouldReturnOnlyPastGoals_WhenTimeTypeIsPast()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankName = "Test Bank",
				BankNumber = "1234567890"
			};

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var currentGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(-10),
				EndDate = DateTimeOffset.UtcNow.AddDays(20),
				Status = SavingGoalStatus.Active.ToString()
			};

			var pastGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(-30),
				EndDate = DateTimeOffset.UtcNow.AddDays(-1),
				Status = SavingGoalStatus.Active.ToString()
			};

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SavingGoals.AddRangeAsync(currentGoal, pastGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetOwnSavingGoalRequest
			{
				PageIndex = 1,
				PageSize = 10,
				TimeType = TimeType.Past
			};
			var query = new GetOwnSavingGoalQuery(filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Single(result.Items);
			Assert.Equal(pastGoal.Id, result.Items[0].Id);
		}

		[Fact]
		public async Task Handle_ShouldFilterByStatus_WhenStatusIsProvided()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankName = "Test Bank",
				BankNumber = "1234567890"
			};

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var activeGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30),
				Status = SavingGoalStatus.Active.ToString()
			};

			var completedGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(-30),
				EndDate = DateTimeOffset.UtcNow.AddDays(20),
				Status = SavingGoalStatus.Completed.ToString()
			};

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SavingGoals.AddRangeAsync(activeGoal, completedGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var filter = new GetOwnSavingGoalRequest
			{
				PageIndex = 1,
				PageSize = 10,
				Status = SavingGoalStatus.Completed
			};
			var query = new GetOwnSavingGoalQuery(filter);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Single(result.Items);
			Assert.Equal(completedGoal.Id, result.Items[0].Id);
		}
	}
}

