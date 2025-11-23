namespace ExpenseAssistant.Tests.Application.Budgets
{
    public class BudgetListQueryHandlerTests : BaseTest
    {
        [Fact]
        public async Task Handle_ShouldReturnBudgetListCorrectly()
        {
            // Arrange
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            // Request
            var request = new GetListBudgetRequest
            {
                StartDate = "01/10/2025",
                EndDate = "30/10/2025",
                CategoryId = null,
                PageIndex = 1,
                PageSize = 10
            };

            var query = new BudgetListQuery(request);

            // Mock UserContextService
            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns(user.Id);

            // Tạo dữ liệu fake
            var budget1 = BudgetFactory.CreateWithDateRange(
                user,
                category.Id,
                new DateTimeOffset(2025, 10, 10, 17, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2025, 10, 19, 17, 0, 0, TimeSpan.Zero),
                amount: 500
            );

            var budget2 = BudgetFactory.CreateWithDateRange(
                user,
                category.Id,
                new DateTimeOffset(2025, 9, 30, 17, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2025, 10, 29, 17, 0, 0, TimeSpan.Zero),
                amount: 300
            );

            var budgetList = new List<Budget> { budget1, budget2 };

            // Mock DbSet
            var budgetMockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgetList);

            // Mock Repo
            var budgetRepo = new Mock<IGenericRepository<Budget>>();
            budgetRepo.Setup(x => x.Entities).Returns(budgetMockSet.Object);
            var paginated = new BasePaginatedList<Budget>(budgetList, 2, 1, 10);
            budgetRepo.Setup(x => x.GetPaginationWithIncludesAsync(
                It.IsAny<string>(),
                It.IsAny<Expression<Func<Budget, bool>>>(),
                It.IsAny<Func<IQueryable<Budget>, IQueryable<Budget>>>(),
                It.IsAny<IEnumerable<Expression<Func<Budget, string?>>>>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Expression<Func<Budget, object>>>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()
            )).ReturnsAsync(paginated);

            // Mock UnitOfWork
            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            uow.Setup(x => x.GetRepository<Budget>()).Returns(budgetRepo.Object);

            // Mock CategoryUtil
            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();
            var categoriesResult = new Dictionary<Guid, CategoryLookupResponse>
            {
                {
                    category.Id,
                    new CategoryLookupResponse
                    {
                        Name = category.Name,
                        Icon = category.Icon,
                    }
                }
            };

            categoryUtil
                .Setup(x => x.GetCategoriesAsync(
                    It.Is<IEnumerable<Guid>>(ids => ids.Contains(category.Id)),
                    user.Id
                ))
                .ReturnsAsync(categoriesResult);

            // Mock Mapper
            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(x => x.Map<BasePaginatedList<BudgetListItemDto>>(It.IsAny<BasePaginatedList<Budget>>()))
              .Returns(new BasePaginatedList<BudgetListItemDto>(
                  new List<BudgetListItemDto>
                  {
                      new() { CategoryId = budget1.CategoryId, Amount = budget1.Amount },
                      new() { CategoryId = budget2.CategoryId, Amount = budget2.Amount }
                  },
                  2, 1, 10
              ));

            var handler = new BudgetListQueryHandler(
                userMock.Object,
                mapper.Object,
                uow.Object,
                categoryUtil.Object
            );

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Budgets.Items.Count);

            Assert.Equal(800, result.TotalBudgetAmount);
            Assert.Equal(0, result.UsedBudgetAmount);
            Assert.Equal(800, result.RemainingBudgetAmount);
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenUserIdIsNull()
        {
            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var mapper = MockingHelper.CreateMock<IMapper>();
            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();

            var handler = new BudgetListQueryHandler(
                userMock.Object,
                mapper.Object,
                uow.Object,
                categoryUtil.Object
            );

            var request = new GetListBudgetRequest
            {
                StartDate = "01/10/2025",
                EndDate = "30/10/2025",
            };

            var query = new BudgetListQuery(request);

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(query, default)
            );

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
            Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
        }

    }
}
