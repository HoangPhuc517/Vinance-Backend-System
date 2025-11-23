namespace ExpenseAssistant.Tests.Application.Debts
{
    public class DeleteDebtCommandHandlerTests : BaseTest
    {
        private static DeleteDebtCommandHandler CreateHandler(
        DatabaseContext context,
        Guid? userId)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

            var logger = MockingHelper.CreateMock<ILogger<DeleteDebtCommandHandler>>();

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));
            uowMock.Setup(u => u.GetRepository<Debt>()).Returns(new GenericRepository<Debt>(context));
            uowMock.Setup(u => u.BeginTransaction()).Verifiable();
            uowMock.Setup(u => u.CommitTransaction()).Verifiable();
            uowMock.Setup(u => u.SaveAsync())
            .Returns(async () =>
            {
                await context.SaveChangesAsync();
            });

            return new DeleteDebtCommandHandler(
                logger.Object,
                uowMock.Object,
                userService.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);
            var handler = CreateHandler(context, null);

            var command = new DeleteDebtCommand(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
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

            var handler = CreateHandler(context, user.Id);
            var command = new DeleteDebtCommand(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageInvalidData, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldDeleteDebtAndTransactionSuccessfully()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateDefault(user);
            await context.Debts.AddAsync(debt);

            var transaction = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id);
            await context.Transactions.AddAsync(transaction);
            debt.TransactionId = transaction.Id;

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);
            var command = new DeleteDebtCommand(debt.Id);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result);
            Assert.True(debt.IsDeleted);
            Assert.True(transaction.IsDeleted);
        }

        [Fact]
        public async Task Handle_ShouldDeleteAllTransactions_WhenDebtPartiallyPaid()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateDefault(user, amount:100000);
            debt.Remain = 50000; // partially paid
            await context.Debts.AddAsync(debt);

            var transaction = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id);
            var transactionPayment = TransactionFactory.CreateWithDebt(user.Id, Guid.NewGuid(), debt.Id, 50000);
            await context.Transactions.AddAsync(transaction);
            debt.TransactionId = transaction.Id;


            debt.Transactions = new List<Transaction> { transaction, transactionPayment };

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);
            var command = new DeleteDebtCommand(debt.Id);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result);
            Assert.All(debt.Transactions, t => Assert.True(t.IsDeleted));
            Assert.True(debt.IsDeleted);
        }
    }
}
