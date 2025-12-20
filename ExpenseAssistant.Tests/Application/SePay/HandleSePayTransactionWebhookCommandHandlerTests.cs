//using ExpenseAssistant.Application.Commands.SePay;
//using ExpenseAssistant.Application.DTOs.Requests.SePay;
//using ExpenseAssistant.Application.Handlers.SePay;
//using ExpenseAssistant.Domain.Enums;
//namespace ExpenseAssistant.Tests.Application.SePay
//{
//	public class HandleSePayTransactionWebhookCommandHandlerTests : BaseTest
//	{
//		private HandleSePayTransactionWebhookCommandHandler CreateHandler(
//			Mock<IBalanceUtil>? balanceUtilMock = null)
//		{
//			balanceUtilMock ??= MockingHelper.CreateMock<IBalanceUtil>();

//			var logger = LoggerFactory.CreateLogger<HandleSePayTransactionWebhookCommandHandler>();

//			return new HandleSePayTransactionWebhookCommandHandler(
//				UnitOfWork,
//				logger,
//				Mapper,
//				balanceUtilMock.Object);
//		}

//		[Fact]
//		public async Task Handle_ShouldThrowBaseException_WhenSavingGoalNotFound()
//		{
//			// Arrange
//			var handler = CreateHandler();
//			var savingGoalId = Guid.NewGuid();
//			var goalIdBytes = savingGoalId.ToByteArray();
//			var hexString = Convert.ToHexString(goalIdBytes);

//			var webhookRequest = new SePayTransactionWebhookRequest
//			{
//				Id = 1,
//				TransferAmount = 100000,
//				Description = hexString,
//				TransactionDate = DateTimeOffset.UtcNow.ToString("O")
//			};

//			var command = new HandleSePayTransactionWebhookCommand(webhookRequest);

//			// Act & Assert
//			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
//			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
//			ex.ErrorMessage.Should().NotBeNull();
//			ex.ErrorMessage.ToString().Should().Contain("Mục tiết kiệm không tồn tại");
//		}

//		[Fact]
//		public async Task Handle_ShouldReturnMessage_WhenTransactionAlreadyExists()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var user = UserFactory.CreateDefault();
//			user.Id = userId;

//			var savingType = new SavingType
//			{
//				Id = Guid.NewGuid(),
//				Name = "Test Type",
//				Status = "Active"
//			};

//			var savingGoal = new SavingGoal
//			{
//				Id = Guid.NewGuid(),
//				UserId = userId,
//				SavingTypeId = savingType.Id,
//				TargetAmount = 1000000,
//				StartDate = DateTimeOffset.UtcNow.AddDays(-10),
//				EndDate = DateTimeOffset.UtcNow.AddDays(20),
//				AmountAvailable = 0
//			};

//			var savingCategory = new DefaultCategory
//			{
//				Id = Guid.NewGuid(),
//				Type = CategoryType.TransferSaving.ToString()
//			};

//			var transactionDate = DateTimeOffset.UtcNow;
//			var existingTransaction = new Transaction
//			{
//				Id = Guid.NewGuid(),
//				UserId = userId,
//				SavingGoalId = savingGoal.Id,
//				CategoryId = savingCategory.Id,
//				Amount = 100000,
//				TransactionDate = transactionDate
//			};

//			await Context.Users.AddAsync(user);
//			await Context.SavingTypes.AddAsync(savingType);
//			await Context.SavingGoals.AddAsync(savingGoal);
//			await Context.DefaultCategories.AddAsync(savingCategory);
//			await Context.Transactions.AddAsync(existingTransaction);
//			await Context.SaveChangesAsync();

//			var handler = CreateHandler();
//			var goalIdBytes = savingGoal.Id.ToByteArray();
//			var hexString = Convert.ToHexString(goalIdBytes);

//			var webhookRequest = new SePayTransactionWebhookRequest
//			{
//				Id = 1,
//				TransferAmount = 100000,
//				Description = hexString,
//				TransactionDate = transactionDate.ToString("O")
//			};

//			var command = new HandleSePayTransactionWebhookCommand(webhookRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.Equal("Giao dịch đã được ghi nhận.", result);
//		}

//		[Fact]
//		public async Task Handle_ShouldCreateTransaction_WhenValid()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var user = UserFactory.CreateDefault();
//			user.Id = userId;
//			user.Balance = 1000000;

//			var savingType = new SavingType
//			{
//				Id = Guid.NewGuid(),
//				Name = "Test Type",
//				Status = "Active"
//			};

//			var savingGoal = new SavingGoal
//			{
//				Id = Guid.NewGuid(),
//				UserId = userId,
//				SavingTypeId = savingType.Id,
//				TargetAmount = 1000000,
//				StartDate = DateTimeOffset.UtcNow.AddDays(-10),
//				EndDate = DateTimeOffset.UtcNow.AddDays(20),
//				AmountAvailable = 0,
//				Status = SavingGoalStatus.Active.ToString()
//			};

//			var savingCategory = new DefaultCategory
//			{
//				Id = Guid.NewGuid(),
//				Type = CategoryType.TransferSaving.ToString()
//			};

//			await Context.Users.AddAsync(user);
//			await Context.SavingTypes.AddAsync(savingType);
//			await Context.SavingGoals.AddAsync(savingGoal);
//			await Context.DefaultCategories.AddAsync(savingCategory);
//			await Context.SaveChangesAsync();

//			var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
//			balanceUtilMock
//				.Setup(x => x.AdjustBalanceAsync(userId, It.IsAny<decimal>(), BalanceEnum.Minus))
//				.Returns(Task.CompletedTask);

//			var handler = CreateHandler(balanceUtilMock: balanceUtilMock);
//			var goalIdBytes = savingGoal.Id.ToByteArray();
//			var hexString = Convert.ToHexString(goalIdBytes);

//			var transferAmount = 100000m;
//			var webhookRequest = new SePayTransactionWebhookRequest
//			{
//				Id = 1,
//				TransferAmount = transferAmount,
//				Description = hexString,
//				TransactionDate = DateTimeOffset.UtcNow.ToString("O")
//			};

//			var command = new HandleSePayTransactionWebhookCommand(webhookRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			Assert.NotNull(result);
//			var transactionId = Guid.Parse(result);
//			var transaction = await Context.Transactions.FindAsync(transactionId);
//			Assert.NotNull(transaction);
//			Assert.Equal(transferAmount, transaction.Amount);
//			Assert.Equal(savingGoal.Id, transaction.SavingGoalId);
//			Assert.Equal(userId, transaction.UserId);

//			var updatedSavingGoal = await Context.SavingGoals.FindAsync(savingGoal.Id);
//			Assert.NotNull(updatedSavingGoal);
//			Assert.Equal(transferAmount, updatedSavingGoal.AmountAvailable);
//		}

//		[Fact]
//		public async Task Handle_ShouldUpdateSavingGoalStatusToCompleted_WhenAmountReachesTarget()
//		{
//			// Arrange
//			var userId = Guid.NewGuid();
//			var user = UserFactory.CreateDefault();
//			user.Id = userId;
//			user.Balance = 1000000;

//			var savingType = new SavingType
//			{
//				Id = Guid.NewGuid(),
//				Name = "Test Type",
//				Status = "Active"
//			};

//			var targetAmount = 1000000m;
//			var existingAmount = 900000m;
//			var transferAmount = 100000m;

//			var savingGoal = new SavingGoal
//			{
//				Id = Guid.NewGuid(),
//				UserId = userId,
//				SavingTypeId = savingType.Id,
//				TargetAmount = targetAmount,
//				StartDate = DateTimeOffset.UtcNow.AddDays(-10),
//				EndDate = DateTimeOffset.UtcNow.AddDays(20),
//				AmountAvailable = existingAmount,
//				Status = SavingGoalStatus.Active.ToString()
//			};

//			var savingCategory = new DefaultCategory
//			{
//				Id = Guid.NewGuid(),
//				Type = CategoryType.TransferSaving.ToString()
//			};

//			await Context.Users.AddAsync(user);
//			await Context.SavingTypes.AddAsync(savingType);
//			await Context.SavingGoals.AddAsync(savingGoal);
//			await Context.DefaultCategories.AddAsync(savingCategory);
//			await Context.SaveChangesAsync();

//			var balanceUtilMock = MockingHelper.CreateMock<IBalanceUtil>();
//			balanceUtilMock
//				.Setup(x => x.AdjustBalanceAsync(userId, It.IsAny<decimal>(), BalanceEnum.Minus))
//				.Returns(Task.CompletedTask);

//			var handler = CreateHandler(balanceUtilMock: balanceUtilMock);
//			var goalIdBytes = savingGoal.Id.ToByteArray();
//			var hexString = Convert.ToHexString(goalIdBytes);

//			var webhookRequest = new SePayTransactionWebhookRequest
//			{
//				Id = 1,
//				TransferAmount = transferAmount,
//				Description = hexString,
//				TransactionDate = DateTimeOffset.UtcNow.ToString("O")
//			};

//			var command = new HandleSePayTransactionWebhookCommand(webhookRequest);

//			// Act
//			var result = await handler.Handle(command, CancellationToken.None);

//			// Assert
//			var updatedSavingGoal = await Context.SavingGoals.FindAsync(savingGoal.Id);
//			Assert.NotNull(updatedSavingGoal);
//			Assert.Equal(targetAmount, updatedSavingGoal.AmountAvailable);
//			Assert.Equal(SavingGoalStatus.Completed.ToString(), updatedSavingGoal.Status);
//		}
//	}
//}

