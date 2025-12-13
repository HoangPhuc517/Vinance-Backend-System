namespace ExpenseAssistant.Tests.Application.Debts
{
    public class UpdateDebtCommandHandlerTests : BaseTest
    {
        private static UpdateDebtCommandHandler CreateHandler(
            DatabaseContext context,
            Guid? userId,
            Mock<IBalanceUtil>? balanceMock = null)
        {
            var userContext = MockingHelper.CreateMock<IUserContextService>();
            userContext.Setup(u => u.GetUserId()).Returns(userId);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Debt>()).Returns(new GenericRepository<Debt>(context));
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));

            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.RollBack()).Verifiable();

            uowMock.Setup(u => u.SaveAsync())
                .Returns(async () =>
                {
                    await context.SaveChangesAsync();
                });

            var logger = MockingHelper.CreateMock<ILogger<UpdateDebtCommandHandler>>();

            return new UpdateDebtCommandHandler(
                logger.Object,
                uowMock.Object,
                userContext.Object,
                balanceMock?.Object ?? MockingHelper.CreateMock<IBalanceUtil>().Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdIsNull()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var handler = CreateHandler(context, null);

            var command = new UpdateDebtCommand(Guid.NewGuid(), new UpdateDebtRequest { Amount = 100000 });

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenDebtNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var cmd = new UpdateDebtCommand(Guid.NewGuid(), new UpdateDebtRequest { Amount = 500 });

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, CancellationToken.None));

            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenTransactionNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user);
            await context.Debts.AddAsync(debt);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var cmd = new UpdateDebtCommand(debt.Id, new UpdateDebtRequest { Amount = 500 });

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, CancellationToken.None));

            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenNewAmountIsLessThanAlreadyPaid()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user, amount: 1000); // alreadyPaid = 800
            debt.Remain = 200;
            await context.Debts.AddAsync(debt);

            var tran = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id, amount: 1000);
            await context.Transactions.AddAsync(tran);

            debt.TransactionId = tran.Id;

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var cmd = new UpdateDebtCommand(debt.Id, new UpdateDebtRequest { Amount = 500 });

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(cmd, CancellationToken.None));

            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUpdateDebtAmount, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldSetRemainZero_WhenAmountEqualsAlreadyPaid()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user, amount: 1000); // alreadyPaid = 800
            debt.Remain = 200;
            await context.Debts.AddAsync(debt);

            var tran = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id, amount: 1000);
            await context.Transactions.AddAsync(tran);

            debt.TransactionId = tran.Id;

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var cmd = new UpdateDebtCommand(debt.Id, new UpdateDebtRequest { Amount = 800 });

            var result = await handler.Handle(cmd, CancellationToken.None);

            Assert.True(result);
            Assert.True(debt.IsPaid);
            Assert.Equal(0, debt.Remain);
        }

        [Fact]
        public async Task Handle_ShouldUpdateRemain_WhenAmountGreaterAndDebtPaid()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user, amount: 1000);
            debt.Remain = 0;
            debt.IsPaid = true;

            await context.Debts.AddAsync(debt);

            var tran = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id, amount: 1000);
            await context.Transactions.AddAsync(tran);

            debt.TransactionId = tran.Id;

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var cmd = new UpdateDebtCommand(debt.Id, new UpdateDebtRequest { Amount = 1500 });

            var result = await handler.Handle(cmd, CancellationToken.None);

            Assert.True(result);
            Assert.False(debt.IsPaid);
            Assert.Equal(500, debt.Remain);
        }

        [Fact]
        public async Task Handle_ShouldCallBalanceUtil_WhenAmountChanged()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user, amount: 1000);
            debt.Remain = 1000;
            await context.Debts.AddAsync(debt);

            var tran = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id, amount: 1000);
            tran.WalletId = Guid.NewGuid();
            await context.Transactions.AddAsync(tran);

            debt.TransactionId = tran.Id;

            await context.SaveChangesAsync();

            var balanceMock = new Mock<IBalanceUtil>();
            balanceMock.Setup(b => b.AdjustBalanceForWalletAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                       .Returns(Task.CompletedTask)
                       .Verifiable();

            var handler = CreateHandler(context, user.Id, balanceMock);

            var cmd = new UpdateDebtCommand(debt.Id, new UpdateDebtRequest { Amount = 1200 });

            await handler.Handle(cmd, CancellationToken.None);

            balanceMock.Verify(b => b.AdjustBalanceForWalletAsync(
                tran.WalletId,
                200,
                BalanceEnum.Minus
            ), Times.Once);
        }
    }
}
