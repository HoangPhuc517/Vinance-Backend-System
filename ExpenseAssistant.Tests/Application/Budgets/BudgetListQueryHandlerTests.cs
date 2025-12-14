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

        [Fact]
        public async Task Handle_ShouldFilterByCategoryId()
        {
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category1 = DefaultCategoryFactory.CreateDefault();
            var category2 = DefaultCategoryFactory.CreateExpense("Ăn uống");

            var request = new GetListBudgetRequest
            {
                StartDate = "01/10/2025",
                EndDate = "31/10/2025",
                CategoryId = category1.Id,
                PageIndex = 1,
                PageSize = 10
            };

            var query = new BudgetListQuery(request);

            var userMock = MockingHelper.CreateMock<IUserContextService>();
            userMock.Setup(x => x.GetUserId()).Returns(user.Id);

            var budgets = new List<Budget>
    {
        BudgetFactory.CreateWithDateRange(user, category1.Id,
            new DateTimeOffset(2025,10,5,0,0,0,TimeSpan.Zero),
            new DateTimeOffset(2025,10,20,0,0,0,TimeSpan.Zero), 500),

        BudgetFactory.CreateWithDateRange(user, category2.Id,
            new DateTimeOffset(2025,10,5,0,0,0,TimeSpan.Zero),
            new DateTimeOffset(2025,10,20,0,0,0,TimeSpan.Zero), 300)
    };

            var mockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgets);

            var repo = new Mock<IGenericRepository<Budget>>();
            repo.Setup(x => x.Entities).Returns(mockSet.Object);
            repo.Setup(x => x.GetPaginationWithIncludesAsync(
                It.IsAny<string>(),
                It.IsAny<Expression<Func<Budget, bool>>>(),
                It.IsAny<Func<IQueryable<Budget>, IQueryable<Budget>>>(),
                It.IsAny<IEnumerable<Expression<Func<Budget, string?>>>>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Expression<Func<Budget, object>>>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()
            )).ReturnsAsync(new BasePaginatedList<Budget>(budgets.Take(1).ToList(), 1, 1, 10));

            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            uow.Setup(x => x.GetRepository<Budget>()).Returns(repo.Object);

            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(x => x.Map<BasePaginatedList<BudgetListItemDto>>(It.IsAny<BasePaginatedList<Budget>>()))
                .Returns(new BasePaginatedList<BudgetListItemDto>(
                    new List<BudgetListItemDto>
                    {
                new() { CategoryId = category1.Id, Amount = 500 }
                    }, 1, 1, 10));

            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();
            categoryUtil.Setup(x => x.GetCategoriesAsync(It.IsAny<IEnumerable<Guid>>(), user.Id))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>());

            var handler = new BudgetListQueryHandler(
                userMock.Object, mapper.Object, uow.Object, categoryUtil.Object);

            var result = await handler.Handle(query, default);

            Assert.Single(result.Budgets.Items);
        }

        [Fact]
        public async Task Handle_ShouldExcludeDeletedBudgets()
        {
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var category = DefaultCategoryFactory.CreateDefault();

            var budget = BudgetFactory.CreateWithDateRange(
                user, category.Id,
                DateTimeOffset.UtcNow.AddDays(-10),
                DateTimeOffset.UtcNow.AddDays(10),
                500
            );
            budget.DeletedTime = DateTimeOffset.UtcNow;

            var budgets = new List<Budget> { budget };

            var mockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgets);

            var repo = new Mock<IGenericRepository<Budget>>();
            repo.Setup(x => x.Entities).Returns(mockSet.Object);
            var paginated = new BasePaginatedList<Budget>(budgets, 2, 1, 10);
            repo.Setup(x => x.GetPaginationWithIncludesAsync(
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

            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            uow.Setup(x => x.GetRepository<Budget>()).Returns(repo.Object);
            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(x =>
                x.Map<BasePaginatedList<BudgetListItemDto>>(It.IsAny<BasePaginatedList<Budget>>())
            ).Returns(new BasePaginatedList<BudgetListItemDto>(
                new List<BudgetListItemDto>(), 0, 1, 10
            ));

            var handler = new BudgetListQueryHandler(
                Mock.Of<IUserContextService>(u => u.GetUserId() == user.Id),
                mapper.Object,
                uow.Object,
                Mock.Of<ICategoryUtil>()
            );

            var query = new BudgetListQuery(new GetListBudgetRequest
            {
                StartDate = "01/10/2025",
                EndDate = "31/10/2025",
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, default);

            Assert.Empty(result.Budgets.Items);
        }

        [Fact]
        public async Task Handle_ShouldFallbackCategory_WhenNotFound()
        {
            var user = UserFactory.CreateDefault(Guid.NewGuid());
            var categoryId = Guid.NewGuid();

            var budget = BudgetFactory.CreateWithDateRange(
                user,
                categoryId,
                DateTimeOffset.UtcNow.AddDays(-1),
                DateTimeOffset.UtcNow.AddDays(5),
                100
            );

            var budgets = new List<Budget> { budget };
            var mockSet = TestAsyncEnumerableHelper.CreateMockDbSet(budgets);

            var repo = new Mock<IGenericRepository<Budget>>();
            repo.Setup(x => x.Entities).Returns(mockSet.Object);
            var paginated = new BasePaginatedList<Budget>(budgets, 2, 1, 10);
            repo.Setup(x => x.GetPaginationWithIncludesAsync(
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

            var uow = MockingHelper.CreateMock<IUnitOfWork>();
            uow.Setup(x => x.GetRepository<Budget>()).Returns(repo.Object);

            var mapper = MockingHelper.CreateMock<IMapper>();
            mapper.Setup(x => x.Map<BasePaginatedList<BudgetListItemDto>>(It.IsAny<BasePaginatedList<Budget>>()))
                .Returns(new BasePaginatedList<BudgetListItemDto>(
                    new List<BudgetListItemDto>
                    {
                new() { CategoryId = categoryId }
                    },
                    1, 1, 10
                ));

            var categoryUtil = MockingHelper.CreateMock<ICategoryUtil>();
            categoryUtil
                .Setup(x => x.GetCategoriesAsync(It.IsAny<IEnumerable<Guid>>(), user.Id))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>()); // EMPTY

            var handler = new BudgetListQueryHandler(
                Mock.Of<IUserContextService>(u => u.GetUserId() == user.Id),
                mapper.Object,
                uow.Object,
                categoryUtil.Object
            );

            var query = new BudgetListQuery(new GetListBudgetRequest
            {
                StartDate = DateTime.UtcNow.AddDays(-2).ToString("dd/MM/yyyy"),
                EndDate = DateTime.UtcNow.AddDays(5).ToString("dd/MM/yyyy"),
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, default);

            var item = result.Budgets.Items[0];
            Assert.Equal("Không xác định", item.CategoryName);
            Assert.Equal("default-icon", item.CategoryIcon);
        }
    }
}
