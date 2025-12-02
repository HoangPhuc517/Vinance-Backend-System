using ExpenseAssistant.Application.Commands.SavingGoals;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class CreateSavingGoalCommandHandlerTests : BaseTest
	{
		private CreateSavingGoalCommandHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null,
			Mock<IFeaturePermissionUtil>? featurePermissionUtilMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();
			featurePermissionUtilMock ??= MockingHelper.CreateMock<IFeaturePermissionUtil>();

			var logger = LoggerFactory.CreateLogger<CreateSavingGoalCommandHandler>();

			return new CreateSavingGoalCommandHandler(
				Mapper,
				UnitOfWork,
				logger,
				userContextServiceMock.Object,
				featurePermissionUtilMock.Object);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserHasNoBankAccount()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new CreateSavingGoalRequest
			{
				SavingTypeId = Guid.NewGuid(),
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};
			var command = new CreateSavingGoalCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Vui lòng liên kết tài khoản ngân hàng.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSavingTypeNotFound()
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
			var request = new CreateSavingGoalRequest
			{
				SavingTypeId = Guid.NewGuid(),
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};
			var command = new CreateSavingGoalCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Loại tiết kiệm không khả dụng.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenStartDateIsInPast()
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

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new CreateSavingGoalRequest
			{
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(-1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};
			var command = new CreateSavingGoalCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Ngày bắt đầu phải không được là ngày ở quá khứ.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenStartDateIsAfterEndDate()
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

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new CreateSavingGoalRequest
			{
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(30),
				EndDate = DateTimeOffset.UtcNow.AddDays(1)
			};
			var command = new CreateSavingGoalCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Ngày bắt đầu phải trước ngày kết thúc.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldReturnGuid_WhenRequestIsValid()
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

			await Context.Users.AddAsync(user);
			await Context.Banks.AddAsync(bank);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new CreateSavingGoalRequest
			{
				SavingTypeId = savingType.Id,
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30),
				Note = "Test note"
			};
			var command = new CreateSavingGoalCommand(request);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.NotEqual(Guid.Empty, result);

			var savedGoal = await Context.SavingGoals
				.FirstOrDefaultAsync(sg => sg.Id == result);
			Assert.NotNull(savedGoal);
			Assert.Equal(userId, savedGoal.UserId);
			Assert.Equal(savingType.Id, savedGoal.SavingTypeId);
			Assert.Equal(1000000, savedGoal.TargetAmount);
		}
	}
}

