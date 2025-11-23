using ExpenseAssistant.Application.Commands.Budget;

namespace ExpenseAssistant.Tests.Application.Budgets
{
    public class UpdateBudgetCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task UpdateBudget_ShouldUpdateSuccessfully_WhenValid()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();
            var newCategory = DefaultCategoryFactory.CreateDefault();

            var endLocal = new DateTimeOffset(2025, 10, 20, 17, 0, 0, TimeSpan.Zero).AddTicks(-1);
            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                User = user,
                CategoryId = category.Id,
                Amount = 200,
                StartDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
                Note = "Old note"
            };

            using (var context = new DatabaseContext(options))
            {
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                context.DefaultCategories.Add(newCategory);
                context.Budgets.Add(budget);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = newCategory.Id,
                    Amount = 500,
                    Note = "Updated",
                    StartDate = new DateTimeOffset(2025, 10, 11, 0, 0, 0, TimeSpan.FromHours(7)),
                    EndDate = new DateTimeOffset(2025, 10, 20, 0, 0, 0, TimeSpan.FromHours(7))
                };

                var command = new UpdateBudgetCommand(budget.Id, request);

                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                var uow = new UnitOfWork(context);
                var logger = MockingHelper.CreateMock<ILogger<UpdateBudgetCommandHandler>>();
                var handler = new UpdateBudgetCommandHandler(logger.Object, userMock.Object, uow);

                // Act
                var result = await handler.Handle(command, CancellationToken.None);

                // Assert
                Assert.True(result);

                var updated = await context.Budgets.FirstAsync();

                Assert.Equal(newCategory.Id, updated.CategoryId);
                Assert.Equal(500, updated.Amount);
                Assert.Equal("Updated", updated.Note);
                Assert.Equal(request.StartDate.ToOffset(TimeSpan.FromHours(7)).ToUniversalTime(), updated.StartDate);
                Assert.Equal(request.EndDate.ToOffset(TimeSpan.FromHours(7)).ToUniversalTime().AddDays(1).AddTicks(-1), updated.EndDate);
            }
        }

        [Fact]
        public async Task UpdateBudget_ShouldThrowUnauthorized_WhenUserNull()
        {
            var handler = new UpdateBudgetCommandHandler(
                Mock.Of<ILogger<UpdateBudgetCommandHandler>>(),
                Mock.Of<IUserContextService>(x => x.GetUserId() == null),
                Mock.Of<IUnitOfWork>()
            );

            var command = new UpdateBudgetCommand(Guid.NewGuid(), new BudgetRequest());

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task UpdateBudget_ShouldThrowBadRequest_WhenBudgetNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            using var context = new DatabaseContext(options);

            var user = UserFactory.CreateDefault(Guid.NewGuid());

            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns(user.Id);

            var uow = new UnitOfWork(context);
            var handler = new UpdateBudgetCommandHandler(
                Mock.Of<ILogger<UpdateBudgetCommandHandler>>(),
                userMock.Object,
                uow
            );

            var command = new UpdateBudgetCommand(Guid.NewGuid(), new BudgetRequest());

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(command, CancellationToken.None));

            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
        }

        [Fact]
        public async Task UpdateBudget_ShouldThrowConflict_WhenDuplicateBudgetExists()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var cat = DefaultCategoryFactory.CreateDefault();

            var endLocal = new DateTimeOffset(2025, 10, 20, 17, 0, 0, TimeSpan.Zero).AddTicks(-1);
            var existing = new Budget
            {
                Id = Guid.NewGuid(),
                User = user,
                CategoryId = cat.Id,
                Amount = 300,
                StartDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
            };

            var conflictBudget = new Budget
            {
                Id = Guid.NewGuid(),
                User = user,
                CategoryId = cat.Id,
                Amount = 222,
                StartDate = existing.StartDate,
                EndDate = existing.EndDate
            };

            using (var context = new DatabaseContext(options))
            {
                context.Users.Add(user);
                context.DefaultCategories.Add(cat);
                context.Budgets.Add(existing);
                context.Budgets.Add(conflictBudget);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                var req = new BudgetRequest
                {
                    CategoryId = cat.Id,
                    Amount = 999,
                    Note = "test",
                    StartDate = existing.StartDate,
                    EndDate = existing.EndDate
                };

                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                var handler = new UpdateBudgetCommandHandler(
                    Mock.Of<ILogger<UpdateBudgetCommandHandler>>(),
                    userMock.Object,
                    new UnitOfWork(context)
                );

                var command = new UpdateBudgetCommand(existing.Id, req);

                var ex = await Assert.ThrowsAsync<BaseException>(() =>
                   handler.Handle(command, CancellationToken.None));

                Assert.Equal(StatusCodes.Status409Conflict, ex.ErrorCode);
                Assert.Equal(ErrorMessages.ErrorMessageConflictBudgetInfor, ex.ErrorMessage);
            }
        }

        [Fact]
        public async Task UpdateBudget_ShouldRecalculateAmountUsed_Correctly()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var cat = DefaultCategoryFactory.CreateDefault();

            var endLocal = new DateTimeOffset(2025, 10, 20, 17, 0, 0, TimeSpan.Zero).AddTicks(-1);
            var budget = new Budget
            {
                User = user,
                CategoryId = cat.Id,
                Amount = 300,
                StartDate = new DateTimeOffset(2025, 10, 9, 17, 0, 0, TimeSpan.Zero),
                EndDate = endLocal,
            };

            var transactions = new List<Transaction>
            {
                new Transaction { User = user, CategoryId = cat.Id, Amount = 50, TransactionDate = budget.StartDate.AddDays(5) },
                new Transaction { User = user, CategoryId = cat.Id, Amount = 70, TransactionDate = budget.StartDate.AddDays(7) }
            };

            using (var context = new DatabaseContext(options))
            {
                context.Users.Add(user);
                context.DefaultCategories.Add(cat);
                context.Budgets.Add(budget);
                context.Transactions.AddRange(transactions);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                var request = new BudgetRequest
                {
                    CategoryId = cat.Id,
                    Amount = 900,
                    Note = "Updated",
                    StartDate = budget.StartDate.ToOffset(TimeSpan.FromHours(7)).AddDays(4),
                    EndDate = budget.EndDate.ToOffset(TimeSpan.FromHours(7)).AddDays(5)
                };

                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                var handler = new UpdateBudgetCommandHandler(
                    Mock.Of<ILogger<UpdateBudgetCommandHandler>>(),
                    userMock.Object,
                    new UnitOfWork(context)
                );

                await handler.Handle(new UpdateBudgetCommand(budget.Id, request), CancellationToken.None);

                var updated = await context.Budgets.FirstAsync();
                Assert.Equal(120, updated.AmountUsed);
                Assert.Equal(request.Amount, updated.Amount);
                Assert.Equal("Updated", updated.Note);
                Assert.Equal(request.StartDate.ToOffset(TimeSpan.FromHours(7)).ToUniversalTime(), updated.StartDate);
                Assert.Equal(request.EndDate.ToOffset(TimeSpan.FromHours(7)).ToUniversalTime(), updated.EndDate);
            }
        }

    }
}
