namespace ExpenseAssistant.Tests.Application.Debts
{
    public class DebtTransactionListQueryHandlerTests : BaseTest
    {
        private static DebtTransactionListQueryHandler CreateHandler(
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

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m => m.Map<ExpenseResponse>(It.IsAny<Transaction>()))
            .Returns((Transaction src) => new ExpenseResponse
            {
                Id = src.Id,
                Amount = src.Amount,
                TransactionDate = src.TransactionDate,
                Category = new CategoryInfo
                {
                    Id = src.CategoryId
                },
                LastUpdatedTime = src.LastUpdatedTime,
                Note = src.Note
            });

            return new DebtTransactionListQueryHandler(
                uowMock.Object,
                userService.Object,
                mapperMock.Object
            );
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
            var query = new DebtTransactionListQuery(Guid.NewGuid(), 1, 10);


            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageInvalidData, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoTransactions()
        {
            // Arrange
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

            var query = new DebtTransactionListQuery(debt.Id, 1, 10);
            
            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Items);
        }

        [Fact]
        public async Task Handle_ShouldReturnGroupedTransactions_WithMappedCategories()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;

            await using var context = new DatabaseContext(options);
            var user = UserFactory.CreateDefault();
            await context.Users.AddAsync(user);

            var debt = DebtFactory.CreateBorrow(user);
            await context.Debts.AddAsync(debt);

            var categories = new List<DefaultCategory>()
            {
                DefaultCategoryFactory.CreateDefault("Mượn nợ", "Borrow"),
                DefaultCategoryFactory.CreateDefault("Trả nợ", "Repay")
            };
            await context.DefaultCategories.AddRangeAsync(categories);

            var transactions = new List<Transaction>()
            {
                TransactionFactory.CreateWithDebt(user.Id, categories[0].Id, debt.Id),
                TransactionFactory.CreateWithDebt(user.Id, categories[^1].Id, debt.Id),
                TransactionFactory.CreateWithDebt(user.Id, categories[^1].Id, debt.Id)
            };

            transactions[0].TransactionDate = new DateTimeOffset(2025, 11, 1, 17, 0, 0, TimeSpan.Zero);
            transactions[1].TransactionDate = new DateTimeOffset(2025, 11, 4, 17, 0, 0, TimeSpan.Zero);
            transactions[2].TransactionDate = new DateTimeOffset(2025, 11, 7, 17, 0, 0, TimeSpan.Zero);

            await context.Transactions.AddRangeAsync(transactions);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, user.Id);

            var query = new DebtTransactionListQuery(debt.Id, 1, 10);

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            var group = result.Items[^1];
            var expense = group.Expenses[0];

            Assert.Equal("Mượn nợ", expense.Category.Name);
            Assert.Equal(3, result.Items.Count);
            Assert.Equal(CategoryType.Borrow.ToString(), group.Expenses[^1].Category.Type);
            Assert.Equal(new DateTimeOffset(2025, 11, 1, 17, 0, 0, TimeSpan.Zero), group.TransactionDate);
        }
    }
}
