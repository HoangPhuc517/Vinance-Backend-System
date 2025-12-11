namespace ExpenseAssistant.Tests.Application.Debts
{
    public class DebtDetailQueryHandlerTests : BaseTest
    {
        private static DebtDetailQueryHandler CreateHandler(
        DatabaseContext context,
        Guid? userId)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetUserId()).Returns(userId);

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

            return new DebtDetailQueryHandler(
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

            // Act
            var act = () => handler.Handle(new DebtDetailQuery(Guid.NewGuid(), null), CancellationToken.None);

            // Assert
            var ex = await Assert.ThrowsAsync<BaseException>(act);
            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenDebtNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            // Act
            var act = () => handler.Handle(new DebtDetailQuery(Guid.NewGuid(), null), CancellationToken.None);

            // Assert
            var ex = await Assert.ThrowsAsync<BaseException>(act);
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageInvalidData, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenTransactionNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateDefault(user);
            await context.Debts.AddAsync(debt);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            // Act
            var act = () => handler.Handle(new DebtDetailQuery(debt.Id, null), CancellationToken.None);

            // Assert
            var ex = await Assert.ThrowsAsync<BaseException>(act);
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageInvalidData, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow400_WhenCategoryNotFound()
        {
            // Arrange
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

            // Act
            var act = () => handler.Handle(new DebtDetailQuery(debt.Id, null), CancellationToken.None);

            // Assert
            var ex = await Assert.ThrowsAsync<BaseException>(act);
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageInvalidCategory, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnDebtDetail_WhenValid()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateDefault(user);
            await context.Debts.AddAsync(debt);

            var category = DefaultCategoryFactory.CreateDefault("Mượn nợ", "Borrow");
            await context.DefaultCategories.AddAsync(category);

            var transaction = TransactionFactory.CreateWithDebt(user.Id, category.Id, debt.Id);
            await context.Transactions.AddAsync(transaction);
            debt.TransactionId = transaction.Id;

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            // Act
            var response = await handler.Handle(new DebtDetailQuery(debt.Id, null), CancellationToken.None);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(debt.Id, response.Id);
            Assert.Equal("Test Owner", response.Owner);
            Assert.Equal("Mượn nợ", response.Category.Name);
        }
    }
}
