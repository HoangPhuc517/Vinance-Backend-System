using ExpenseAssistant.Application.Commands.SavingGoals;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;
using ExpenseAssistant.Domain.Enums;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class CreateSavingTransactionCommandHandlerTests : BaseTest
	{
		private CreateSavingTransactionCommandHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null,
			Mock<IBalanceUtil>? balanceUtilMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();
			balanceUtilMock ??= MockingHelper.CreateMock<IBalanceUtil>();

			var logger = LoggerFactory.CreateLogger<CreateSavingTransactionCommandHandler>();

			return new CreateSavingTransactionCommandHandler(
				Mapper,
				UnitOfWork,
				logger,
				userContextServiceMock.Object,
				balanceUtilMock.Object);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSavingGoalNotFound()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new CreateSavingTransactionRequest
			{
				Amount = 100000
			};
			var command = new CreateSavingTransactionCommand(Guid.NewGuid(), request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Không tìm thấy mục tiết kiệm của bạn", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSavingCategoryNotFound()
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
			var request = new CreateSavingTransactionRequest
			{
				Amount = 100000
			};
			var command = new CreateSavingTransactionCommand(savingGoal.Id, request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Tính năng tiết kiệm không còn khả dụng.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserDoesNotOwnSavingGoal()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var otherUserId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			var otherUser = UserFactory.CreateDefault();
			otherUser.Id = otherUserId;
			otherUser.Email = "other@example.com";

			var savingType = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Test Type",
				Status = "Active"
			};

			var savingCategory = new DefaultCategory
			{
				Id = Guid.NewGuid(),
				Type = CategoryType.Saving.ToString()
			};

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = otherUserId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};

			await Context.Users.AddRangeAsync(user, otherUser);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.DefaultCategories.AddAsync(savingCategory);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new CreateSavingTransactionRequest
			{
				Amount = 100000
			};
			var command = new CreateSavingTransactionCommand(savingGoal.Id, request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Bạn không có quyền truy cập tài nguyên này.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldCreateTransactionAndUpdateGoal_WhenRequestIsValid()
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
				Type = CategoryType.Saving.ToString()
			};

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				AmountAvailable = 0,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30),
				Status = SavingGoalStatus.Active.ToString()
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.DefaultCategories.AddAsync(savingCategory);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
			balanceUtilMock
				.Setup(x => x.AdjustBalanceAsync(userId, It.IsAny<decimal>(), BalanceEnum.Minus))
				.Returns(Task.CompletedTask);

			var handler = CreateHandler(
				userContextServiceMock: userContextServiceMock,
				balanceUtilMock: balanceUtilMock);
			var request = new CreateSavingTransactionRequest
			{
				Amount = 100000
			};
			var command = new CreateSavingTransactionCommand(savingGoal.Id, request);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.NotEqual(Guid.Empty, result);

			var savedTransaction = await Context.Transactions
				.FirstOrDefaultAsync(t => t.Id == result);
			Assert.NotNull(savedTransaction);
			Assert.Equal(userId, savedTransaction.UserId);
			Assert.Equal(savingGoal.Id, savedTransaction.SavingGoalId);
			Assert.Equal(100000, savedTransaction.Amount);

			var updatedGoal = await Context.SavingGoals
				.FirstOrDefaultAsync(sg => sg.Id == savingGoal.Id);
			Assert.NotNull(updatedGoal);
			Assert.Equal(100000, updatedGoal.AmountAvailable);

			balanceUtilMock.VerifyCalled(
				x => x.AdjustBalanceAsync(userId, 100000, BalanceEnum.Minus),
				Times.Once());
		}

		[Fact]
		public async Task Handle_ShouldUpdateGoalStatusToCompleted_WhenAmountReachesTarget()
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
				Type = CategoryType.Saving.ToString()
			};

			var savingGoal = new SavingGoal
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				AmountAvailable = 900000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30),
				Status = SavingGoalStatus.Active.ToString()
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.DefaultCategories.AddAsync(savingCategory);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
			balanceUtilMock
				.Setup(x => x.AdjustBalanceAsync(userId, It.IsAny<decimal>(), BalanceEnum.Minus))
				.Returns(Task.CompletedTask);

			var handler = CreateHandler(
				userContextServiceMock: userContextServiceMock,
				balanceUtilMock: balanceUtilMock);
			var request = new CreateSavingTransactionRequest
			{
				Amount = 100000
			};
			var command = new CreateSavingTransactionCommand(savingGoal.Id, request);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			var updatedGoal = await Context.SavingGoals
				.FirstOrDefaultAsync(sg => sg.Id == savingGoal.Id);
			Assert.NotNull(updatedGoal);
			Assert.Equal(1000000, updatedGoal.AmountAvailable);
			Assert.Equal(SavingGoalStatus.Completed.ToString(), updatedGoal.Status);
		}
	}
}

