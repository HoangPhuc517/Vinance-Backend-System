namespace ExpenseAssistant.Tests.Application.Budgets
{
    public class BudgetDateRangeListQueryHandlerTests : BaseTest
    {
        [Fact]
        public void MergeContainedRanges_ShouldRemoveContainedRanges()
        {
            // Arrange
            var ranges = new List<GetBudgetDateRangeResponse>
            {
                new() { StartDate = new DateTimeOffset(2025, 1, 1, 0,0,0, TimeSpan.Zero), EndDate = new DateTimeOffset(2025, 1, 10, 0,0,0, TimeSpan.Zero) },
                new() { StartDate = new DateTimeOffset(2025, 1, 2, 0,0,0, TimeSpan.Zero), EndDate = new DateTimeOffset(2025, 1, 5, 0,0,0, TimeSpan.Zero) }
            };

            // Act
            var result = BudgetDateRangeListQueryHandler.MergeContainedRanges(ranges);

            // Assert
            Assert.Single(result);
            Assert.Equal(ranges[0].StartDate, result[0].StartDate);
            Assert.Equal(ranges[0].EndDate, result[0].EndDate);
        }

        [Fact]
        public void MergeContainedRanges_ShouldKeepSeparateRanges()
        {
            var ranges = new List<GetBudgetDateRangeResponse>
        {
            new() { StartDate = new DateTimeOffset(2025,1,1,0,0,0, TimeSpan.Zero), EndDate = new DateTimeOffset(2025,1,10,0,0,0,TimeSpan.Zero)},
            new() { StartDate = new DateTimeOffset(2025,2,1,0,0,0, TimeSpan.Zero), EndDate = new DateTimeOffset(2025,2,5,0,0,0,TimeSpan.Zero)}
        };

            var result = BudgetDateRangeListQueryHandler.MergeContainedRanges(ranges);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task Handle_ShouldThrow401_WhenUserIdNull()
        {
            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            var handler = new BudgetDateRangeListQueryHandler(userMock.Object, uowMock.Object);

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(new BudgetDateRangeListQuery(), default));
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldThrow404_WhenNoBudgets()
        {
            var user = UserFactory.CreateDefault(Guid.NewGuid());

            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns(user.Id);
            var budgetRepo = MockingHelper.CreateMock<IGenericRepository<Budget>>();
            var budgetList = new List<Budget>();

            var budgetMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgetList);
            budgetRepo.Setup(r => r.Entities).Returns(budgetMockSet.Object);
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(x => x.GetRepository<Budget>()).Returns(budgetRepo.Object);

            var handler = new BudgetDateRangeListQueryHandler(userMock.Object, uowMock.Object);

            var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(new BudgetDateRangeListQuery(), default));
            Assert.Equal(ErrorMessages.ErrorMessageBudgetNotFound, ex.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnMergedRanges()
        {
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var now = DateTimeOffset.UtcNow;
            var category = DefaultCategoryFactory.CreateDefault();

            var budget1 = BudgetFactory.CreateWithDateRange(
                user: user,
                categoryId: category.Id,
                startDate: now,
                endDate: now.AddDays(10));

            var budget2 = BudgetFactory.CreateWithDateRange(
                user: user,
                categoryId: category.Id,
                startDate: now.AddDays(2),
                endDate: now.AddDays(5));

            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns(user.Id);

            var budgetRepo = MockingHelper.CreateMock<IGenericRepository<Budget>>();
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            var budgetList = new List<Budget> { budget1, budget2 };

            var budgetMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgetList);
            budgetRepo.Setup(r => r.Entities).Returns(budgetMockSet.Object);
            uowMock.Setup(x => x.GetRepository<Budget>()).Returns(budgetRepo.Object);

            var handler = new BudgetDateRangeListQueryHandler(userMock.Object, uowMock.Object);

            var result = await handler.Handle(new BudgetDateRangeListQuery(), default);

            Assert.Single(result);
            Assert.Equal(budget1.StartDate, result[0].StartDate);
            Assert.Equal(budget1.EndDate, result[0].EndDate);
        }

        [Fact]
        public async Task Handle_ShouldReturnUnMergedRanges()
        {
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var now = DateTimeOffset.UtcNow;
            var category = DefaultCategoryFactory.CreateDefault();

            var budget1 = BudgetFactory.CreateWithDateRange(
                user: user,
                categoryId: category.Id,
                startDate: now,
                endDate: now.AddDays(10));

            var budget2 = BudgetFactory.CreateWithDateRange(
                user: user,
                categoryId: category.Id,
                startDate: now.AddDays(-2),
                endDate: now.AddDays(5));

            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns(user.Id);

            var budgetRepo = MockingHelper.CreateMock<IGenericRepository<Budget>>();
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            var budgetList = new List<Budget> { budget1, budget2 };

            var budgetMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgetList);
            budgetRepo.Setup(r => r.Entities).Returns(budgetMockSet.Object);
            uowMock.Setup(x => x.GetRepository<Budget>()).Returns(budgetRepo.Object);

            var handler = new BudgetDateRangeListQueryHandler(userMock.Object, uowMock.Object);

            var result = await handler.Handle(new BudgetDateRangeListQuery(), default);

            Assert.Equal(2, result.Count);

            Assert.Collection(result,
                item =>
                {
                    Assert.Equal(budget2.StartDate, item.StartDate);
                    Assert.Equal(budget2.EndDate, item.EndDate);
                },
                item =>
                {
                    Assert.Equal(budget1.StartDate, item.StartDate);
                    Assert.Equal(budget1.EndDate, item.EndDate);
                }
            );
        }
    }
}
