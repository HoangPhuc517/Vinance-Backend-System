using ExpenseAssistant.Application.Mappers;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseAssistant.Tests.Application.Budgets
{
    public class BudgetDetailQueryHandlerTest : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnBudgetDetailCorrectly_InMemoryDb()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                .Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            var budget = BudgetFactory.CreateWithDateRange(
                user,
                category.Id,
                startDate: new DateTimeOffset(2025, 10, 10, 17, 0, 0, TimeSpan.Zero),
                endDate: new DateTimeOffset(2025, 10, 19, 17, 0, 0, TimeSpan.Zero),
                amount: 500
            );

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                context.Budgets.Add(budget);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var handler = new BudgetDetailQueryHandler(userMock.Object, uow, mapper);
                var query = new BudgetDetailQuery(budget.Id);

                // Act
                var result = await handler.Handle(query, default);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(result.DailyExpenses.Count, (budget.EndDate - budget.StartDate).Days + 1);
                Assert.Equal(
                    budget.StartDate.Date,
                    result.DailyExpenses[0].TransactionDate.Date
                );
                Assert.Equal(
                    budget.EndDate.Date,
                    result.DailyExpenses[^1].TransactionDate.Date
                );
                Assert.Equal(10, result.DailyExpenses.Count);
                Assert.Equal(budget.Id, result.Id);
                Assert.Equal(budget.Amount, result.Amount);
                Assert.Equal(category.Name, result.CategoryName);
                Assert.Equal(category.Icon, result.CategoryIcon);
            }
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenUserIdIsNull()
        {
            // Arrange
            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            var mapper = MockingHelper.CreateMock<IMapper>();

            var handler = new BudgetDetailQueryHandler(userMock.Object, uow.Object, mapper.Object);

            var query = new BudgetDetailQuery(Guid.NewGuid());

            // Act + Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(query, default)
            );

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFound_WhenBudgetDoesNotExist_InMemoryDb()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB riêng cho test
                .Options;

            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            var budget = BudgetFactory.CreateWithDateRange(
                user,
                category.Id,
                new DateTimeOffset(2025, 10, 10, 17, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2025, 10, 19, 17, 0, 0, TimeSpan.Zero),
                amount: 500
            );

            using (var context = new DatabaseContext(options))
            {
                // Add data to in-memory DB
                context.Users.Add(user);
                context.DefaultCategories.Add(category);
                context.Budgets.Add(budget);
                await context.SaveChangesAsync();
            }

            using (var context = new DatabaseContext(options))
            {
                // Mock user service
                var userMock = MockingHelper.CreateMock<IUserContextService>();
                userMock.Setup(x => x.GetUserId()).Returns(user.Id);

                // Use real UnitOfWork with InMemory DbContext
                var uow = new UnitOfWork(context);

                // Mapper
                var mapperConfig = new MapperConfiguration(
                    cfg => cfg.AddProfile<MappingProfile>(),
                    NullLoggerFactory.Instance
                );

                var mapper = new Mapper(mapperConfig);

                var handler = new BudgetDetailQueryHandler(userMock.Object, uow, mapper);
                var query = new BudgetDetailQuery(Guid.NewGuid());

                // Act
                var ex = await Assert.ThrowsAsync<BaseException>(() =>
                    handler.Handle(query, default)
                );

                // Assert
                Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
                Assert.Equal(ErrorMessages.ErrorMessageNotFound, ex.ErrorMessage);
            }
        }

        [Fact]
        public void CalculateStatisticData_ShouldWork_WhenBudgetNotStarted()
        {
            // Arrange
            var today = DateTimeOffset.UtcNow;
            var budget = new Budget
            {
                Amount = 300,
                AmountUsed = 0,
                StartDate = today.AddDays(5),
                EndDate = today.AddDays(15)
            };

            // Act
            var result = BudgetDetailQueryHandler.CalculateStatisticData(budget);

            // Assert
            Assert.Equal(result.ActualAverageDailySpending * (decimal)(budget.EndDate.Date - budget.StartDate.Date).TotalDays, result.ExpectedTotalSpending);
            Assert.Equal(0, result.ActualAverageDailySpending);
            Assert.Equal(budget.Amount / (decimal)(budget.EndDate - budget.StartDate).TotalDays, result.RecommendedDailySpending);
        }


        [Fact]
        public void CalculateStatisticData_ShouldWork_WhenBudgetInProgress()
        {
            // Arrange
            var today = DateTimeOffset.UtcNow;
            var budget = new Budget
            {
                Amount = 1000,
                AmountUsed = 400,
                StartDate = today.AddDays(-5),
                EndDate = today.AddDays(5)
            };

            // Act
            var result = BudgetDetailQueryHandler.CalculateStatisticData(budget);

            var elapsed = (decimal)(today.Date - budget.StartDate.Date).TotalDays;
            var remaining = (decimal)(budget.EndDate.Date - today.Date).TotalDays;

            // Assert
            Assert.Equal(result.ActualAverageDailySpending * (decimal)(budget.EndDate.Date - budget.StartDate.Date).TotalDays, result.ExpectedTotalSpending);

            Assert.Equal(budget.AmountUsed / elapsed, result.ActualAverageDailySpending, 4);

            Assert.Equal((budget.Amount - budget.AmountUsed) / remaining, result.RecommendedDailySpending, 4);
        }


        [Fact]
        public void CalculateStatisticData_ShouldWork_WhenBudgetEnded()
        {
            // Arrange
            var today = DateTimeOffset.UtcNow;
            var budget = new Budget
            {
                Amount = 600,
                AmountUsed = 550,
                StartDate = today.AddDays(-20),
                EndDate = today.AddDays(-5)
            };

            // Act
            var result = BudgetDetailQueryHandler.CalculateStatisticData(budget);

            var totalDays = (decimal)(budget.EndDate.Date - budget.StartDate.Date).TotalDays;

            // Assert
            Assert.Equal(result.ActualAverageDailySpending * totalDays, result.ExpectedTotalSpending);
            Assert.Equal(budget.AmountUsed / totalDays, result.ActualAverageDailySpending);
            Assert.Equal(0, result.RecommendedDailySpending);
        }

    }
}
