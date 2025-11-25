using ExpenseAssistant.Application.Commands.Budget;

namespace ExpenseAssistant.Tests.Application.Budgets
{
    public class DeleteBudgetCommandHandlerTests : BaseTest
    {
        [Fact]
        public async Task DeleteBudget_ShouldSoftDeleteBudget_WhenExists()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());

            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                User = user,
                CategoryId = Guid.NewGuid(),
                Amount = 1000,
                StartDate = DateTimeOffset.UtcNow,
                EndDate = DateTimeOffset.UtcNow.AddDays(10)
            };

            using (var context = new DatabaseContext(options))
            {
                context.Users.Add(user);
                context.Budgets.Add(budget);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                var uow = new UnitOfWork(context);
                var logger = MockingHelper.CreateMock<ILogger<DeleteBudgetCommandHandler>>();

                var handler = new DeleteBudgetCommandHandler(logger.Object, userMock.Object, uow);

                var command = new DeleteBudgetCommand(budget.Id);

                // Act
                var result = await handler.Handle(command, CancellationToken.None);

                // Assert
                Assert.True(result);

                var deletedBudget = await context.Budgets.FirstAsync();
                Assert.NotNull(deletedBudget.DeletedTime);
                Assert.True(deletedBudget.IsDeleted);
            }
        }

        [Fact]
        public async Task DeleteBudget_ShouldThrowNotFound_WhenBudgetDoesNotExist()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());

            using (var context = new DatabaseContext(options))
            {
                context.Users.Add(user);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                var uow = new UnitOfWork(context);
                var logger = MockingHelper.CreateMock<ILogger<DeleteBudgetCommandHandler>>();

                var handler = new DeleteBudgetCommandHandler(logger.Object, userMock.Object, uow);

                var command = new DeleteBudgetCommand(Guid.NewGuid());

                // Act & Assert
                var ex = await Assert.ThrowsAsync<BaseException>(() =>
                    handler.Handle(command, CancellationToken.None));

                Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
                Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
            }
        }

        [Fact]
        public async Task DeleteBudget_ShouldThrowUnauthorized_WhenUserIdIsNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using (var context = new DatabaseContext(options))
            {
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

                var uow = new UnitOfWork(context);
                var logger = MockingHelper.CreateMock<ILogger<DeleteBudgetCommandHandler>>();

                var handler = new DeleteBudgetCommandHandler(logger.Object, userMock.Object, uow);

                var command = new DeleteBudgetCommand(Guid.NewGuid());

                // Act & Assert
                var ex = await Assert.ThrowsAsync<BaseException>(() =>
                    handler.Handle(command, CancellationToken.None));

                Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
                Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
            }
        }

    }
}
