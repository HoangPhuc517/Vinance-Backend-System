using ExpenseAssistant.Application.Commands.SavingGoals;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;
using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class UpdateSavingGoalCommandHandlerTests : BaseTest
	{
		private UpdateSavingGoalCommandHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();

			var logger = LoggerFactory.CreateLogger<UpdateSavingGoalCommandHandler>();

			return new UpdateSavingGoalCommandHandler(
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
			var updateRequest = new UpdateSavingGoalRequest();
			var command = new UpdateSavingGoalCommand(Guid.NewGuid(), updateRequest);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Không tìm thấy mục tiết kiệm của bạn", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenSavingTypeNotFound()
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
			var updateRequest = new UpdateSavingGoalRequest
			{
				SavingTypeId = Guid.NewGuid()
			};
			var command = new UpdateSavingGoalCommand(savingGoal.Id, updateRequest);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal("Loại tiết kiệm không khả dụng", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenStartDateIsInPast()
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
			var updateRequest = new UpdateSavingGoalRequest
			{
				StartDate = DateTimeOffset.UtcNow.AddDays(-1)
			};
			var command = new UpdateSavingGoalCommand(savingGoal.Id, updateRequest);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Ngày bắt đầu không được là ngày ở quá khứ.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenEndDateIsInPast()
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
			var updateRequest = new UpdateSavingGoalRequest
			{
				EndDate = DateTimeOffset.UtcNow.AddDays(-1)
			};
			var command = new UpdateSavingGoalCommand(savingGoal.Id, updateRequest);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Ngày kết thúc không được là ngày ở quá khứ.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenStartDateIsAfterEndDate()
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
			var updateRequest = new UpdateSavingGoalRequest
			{
				StartDate = DateTimeOffset.UtcNow.AddDays(30),
				EndDate = DateTimeOffset.UtcNow.AddDays(1)
			};
			var command = new UpdateSavingGoalCommand(savingGoal.Id, updateRequest);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Ngày bắt đầu phải trước ngày kết thúc.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldUpdateSavingGoal_WhenRequestIsValid()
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
				EndDate = DateTimeOffset.UtcNow.AddDays(30),
				Note = "Old note"
			};

			await Context.Users.AddAsync(user);
			await Context.SavingTypes.AddAsync(savingType);
			await Context.SavingGoals.AddAsync(savingGoal);
			await Context.SaveChangesAsync();

			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var updateRequest = new UpdateSavingGoalRequest
			{
				TargetAmount = 2000000,
				Note = "Updated note"
			};
			var command = new UpdateSavingGoalCommand(savingGoal.Id, updateRequest);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.Equal(Unit.Value, result);

			var updatedGoal = await Context.SavingGoals
				.FirstOrDefaultAsync(sg => sg.Id == savingGoal.Id);
			Assert.NotNull(updatedGoal);
			Assert.Equal(2000000, updatedGoal.TargetAmount);
			Assert.Equal("Updated note", updatedGoal.Note);
		}
	}
}

