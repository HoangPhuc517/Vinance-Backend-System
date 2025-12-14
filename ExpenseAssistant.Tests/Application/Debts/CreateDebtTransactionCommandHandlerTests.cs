namespace ExpenseAssistant.Tests.Application.Debts
{
    public class CreateDebtTransactionCommandHandlerTests : BaseTest
    {
        private static CreateDebtTransactionCommandHandler CreateHandler(
        DatabaseContext context,
        Guid? userId,
        Mock<IBalanceUtil>? balanceUtilMock = null)
        {
            var logger = MockingHelper.CreateMock<ILogger<CreateDebtTransactionCommandHandler>>();

            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var balanceUtil = balanceUtilMock ?? MockingHelper.CreateMock<IBalanceUtil>();
            balanceUtil.Setup(b => b.AdjustBalanceForWalletAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                       .Returns(Task.CompletedTask);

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

            return new CreateDebtTransactionCommandHandler(
                logger.Object,
                uowMock.Object,
                userService.Object,
                balanceUtil.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldCreateTransactionSuccessfully()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            // Seed category
            var category = DefaultCategoryFactory.CreateDefault("Thu nợ", CategoryType.DebtCollection.ToString());
            context.DefaultCategories.Add(category);
            await context.SaveChangesAsync();

            // Seed debt
            var debt = new Debt
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = 200000,
                Remain = 200000,
                Type = CategoryType.DebtCollection.ToString()
            };
            context.Debts.Add(debt);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            var request = new CreateDebtTransactionRequest
            {
                DebtId = debt.Id,
                CategoryId = category.Id,
                Amount = 100000,
                Note = "Thu nợ 100k",
                TransactionDate = DateTimeOffset.UtcNow
            };

            var command = new CreateDebtTransactionCommand(request);

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            var transaction = await context.Transactions.FindAsync(result);
            Assert.NotNull(transaction);
            Assert.Equal(100000, transaction.Amount);
            Assert.Equal(debt.Id, transaction.DebtId);

            var updatedDebt = await context.Debts.FindAsync(debt.Id);
            Assert.Equal(100000, updatedDebt?.Remain);
            Assert.False(updatedDebt?.IsPaid);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, null);

            var command = new CreateDebtTransactionCommand(new CreateDebtTransactionRequest());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenCategoryNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            var handler = CreateHandler(context, userId);

            var request = new CreateDebtTransactionRequest
            {
                CategoryId = Guid.NewGuid()
            };

            var command = new CreateDebtTransactionCommand(request);

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenDebtNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            // Seed valid category
            var category = DefaultCategoryFactory.CreateDefault("Trả nợ", CategoryType.Repay.ToString());
            context.DefaultCategories.Add(category);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            var request = new CreateDebtTransactionRequest
            {
                CategoryId = category.Id,
                DebtId = Guid.NewGuid(),   // Debt không tồn tại
                Amount = 100000
            };

            var command = new CreateDebtTransactionCommand(request);

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, default));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldMarkDebtPaid_WhenRemainBecomesZero()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            await using var context = new DatabaseContext(options);

            var userId = Guid.NewGuid();

            var category = DefaultCategoryFactory.CreateDefault("Trả nợ", CategoryType.Repay.ToString());
            context.DefaultCategories.Add(category);
            await context.SaveChangesAsync();

            var debt = new Debt
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = 100000,
                Remain = 100000,
            };
            context.Debts.Add(debt);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, userId);

            var command = new CreateDebtTransactionCommand(new CreateDebtTransactionRequest
            {
                DebtId = debt.Id,
                CategoryId = category.Id,
                Amount = 100000,
                TransactionDate = DateTimeOffset.UtcNow
            });

            await handler.Handle(command, default);

            var updatedDebt = await context.Debts.FindAsync(debt.Id);
            Assert.True(updatedDebt?.IsPaid);
            Assert.Equal(0, updatedDebt?.Remain);
        }
    }
}
