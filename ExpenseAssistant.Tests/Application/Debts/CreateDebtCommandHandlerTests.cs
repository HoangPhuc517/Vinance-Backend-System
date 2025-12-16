namespace ExpenseAssistant.Tests.Application.Debts
{
    public class CreateDebtCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldCreateDebtSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            // Mock UserContextService
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            // Mock BalanceUtil
            var balanceUtil = MockingHelper.CreateMock<IBalanceUtil>();
            balanceUtil
                .Setup(b => b.AdjustBalanceForWalletAsync(Guid.NewGuid(), It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                .Returns(Task.CompletedTask);

            var logger = MockingHelper.CreateMock<ILogger<CreateDebtCommandHandler>>();

            // Seed Category
            var category = DefaultCategoryFactory.CreateDefault("Mượn nợ", CategoryType.Borrow.ToString());

            context.DefaultCategories.Add(category);
            await context.SaveChangesAsync();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));
            uowMock.Setup(u => u.GetRepository<DefaultCategory>()).Returns(new GenericRepository<DefaultCategory>(context));
            uowMock.Setup(u => u.GetRepository<Debt>()).Returns(new GenericRepository<Debt>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            var handler = new CreateDebtCommandHandler(
                logger.Object,
                uowMock.Object,
                userService.Object,
                balanceUtil.Object
            );

            var request = new CreateDebtRequest
            {
                CategoryId = category.Id,
                Amount = 100000,
                Owner = "John",
                Note = "Test debt",
                TransactionDate = DateTimeOffset.UtcNow,
                EstimateDate = DateTimeOffset.UtcNow.AddDays(5),
                WalletId = Guid.NewGuid()
            };

            var command = new CreateDebtCommand(request);

            // Act
            var transactionId = await handler.Handle(command, default);

            // Assert
            var debt = await context.Debts.FirstOrDefaultAsync(d => d.TransactionId == transactionId);
            var transaction = await context.Transactions.FindAsync(transactionId);

            Assert.NotNull(debt);
            Assert.NotNull(transaction);

            Assert.Equal(userId, debt.UserId);
            Assert.Equal(100000, debt.Amount);
            Assert.Equal(100000, debt.Remain);
            Assert.Equal("John", debt.Owner);

            Assert.Equal(category.Id, transaction.CategoryId);
            Assert.Equal("Test debt", transaction.Note);

            balanceUtil.Verify(b => b.AdjustBalanceForWalletAsync(request.WalletId, 100000, BalanceEnum.Plus), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            // Mock null User
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns((Guid?)null);

            var logger = MockingHelper.CreateMock<ILogger<CreateDebtCommandHandler>>();
            var balanceUtil = MockingHelper.CreateMock<IBalanceUtil>();

            var handler = new CreateDebtCommandHandler(
                logger.Object,
                new UnitOfWork(context),
                userService.Object,
                balanceUtil.Object
            );

            var request = new CreateDebtRequest
            {
                CategoryId = Guid.NewGuid(),
                Amount = 100000,
                TransactionDate = DateTimeOffset.UtcNow
            };

            var command = new CreateDebtCommand(request);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenCategoryNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var balanceUtil = MockingHelper.CreateMock<IBalanceUtil>();
            var logger = MockingHelper.CreateMock<ILogger<CreateDebtCommandHandler>>();

            var handler = new CreateDebtCommandHandler(
                logger.Object,
                new UnitOfWork(context),
                userService.Object,
                balanceUtil.Object
            );

            var request = new CreateDebtRequest
            {
                CategoryId = Guid.NewGuid(), // không tồn tại trong DB
                Amount = 100000,
                TransactionDate = DateTimeOffset.UtcNow
            };

            var command = new CreateDebtCommand(request);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageInvalidCategory, ex.ErrorMessage);
        }
    }
}
