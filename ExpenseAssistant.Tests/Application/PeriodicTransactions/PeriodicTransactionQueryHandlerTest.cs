namespace ExpenseAssistant.Tests.Application.PeriodicTransactions
{
    public class PeriodicTransactionQueryHandlerTest : BaseTest
    {
        private readonly Mock<IUserContextService> _mockUserContext;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly ILogger<PeriodicTransactionQueryHandler> _logger;

        public PeriodicTransactionQueryHandlerTest()
        {
            _mockUserContext = new Mock<IUserContextService>();
            _mockCategoryUtil = new Mock<ICategoryUtil>();
            _logger = Mock.Of<ILogger<PeriodicTransactionQueryHandler>>();
        }

        private PeriodicTransactionQueryHandler CreateHandler()
        {
            return new PeriodicTransactionQueryHandler(
                UnitOfWork,
                Mapper,
                _mockUserContext.Object,
                _mockCategoryUtil.Object,
                _logger
            );
        }

        private async Task<PeriodicTransaction> CreateEntity(Guid userId, Guid cateId, string type, bool isActive, DateTimeOffset created)
        {
            var entity = new PeriodicTransaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CategoryId = cateId,
                TypeOfPeriod = type,
                IsActive = isActive,
                CreatedTime = created,
                Amount = 100
            };

            await Context.PeriodicTransactions.AddAsync(entity);
            await SaveAndClearAsync();
            return entity;
        }

        private void SetupCategory(Guid cateId)
        {
            _mockCategoryUtil
                .Setup(x => x.GetCategoriesAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<Guid>()))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cateId, new CategoryLookupResponse
                        {
                            Id = cateId,
                            Name = "Food",
                            Icon = "🍔",
                            Type = "Expense"
                        }
                    }
                });
        }

        // -------------------------------------------------------------
        // CASE 1 — Success
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnPaginatedResult_WhenSuccess()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateId = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);
            SetupCategory(cateId);

            await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow);

            var handler = CreateHandler();
            var query = new PeriodicTransactionQuery(new GetPeriodicTransactionRequest());

            var result = await handler.Handle(query, default);

            result.Items.Should().HaveCount(1);
            result.Items.First().Category.Name.Should().Be("Food");
        }

        // -------------------------------------------------------------
        // CASE 2 — UserId null
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUserContext.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var handler = CreateHandler();
            var query = new PeriodicTransactionQuery(new GetPeriodicTransactionRequest());

            await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, default));
        }

        // -------------------------------------------------------------
        // CASE 3 — Empty
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNoData()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);

            _mockCategoryUtil
                .Setup(x => x.GetCategoriesAsync(It.IsAny<IEnumerable<Guid>>(), userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>());

            var handler = CreateHandler();

            var result = await handler.Handle(
                new PeriodicTransactionQuery(new GetPeriodicTransactionRequest()), default);

            result.Items.Should().BeEmpty();
            result.TotalItems.Should().Be(0);
        }

        // -------------------------------------------------------------
        // CASE 4 — Category missing
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFallback_WhenCategoryNotFound()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateId = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);

            await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow);

            _mockCategoryUtil
                .Setup(x => x.GetCategoriesAsync(It.IsAny<IEnumerable<Guid>>(), userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>());

            var handler = CreateHandler();
            var result = await handler.Handle(
                new PeriodicTransactionQuery(new GetPeriodicTransactionRequest()), default);

            var item = result.Items.First();
            item.Category.Name.Should().Be("Không xác định");
        }

        // -------------------------------------------------------------
        // CASE 5 — Filter CategoryId
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByCategory()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateA = Guid.NewGuid();
            Guid cateB = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);
            SetupCategory(cateA);

            await CreateEntity(userId, cateA, "Monthly", true, DateTimeOffset.UtcNow);
            await CreateEntity(userId, cateB, "Monthly", true, DateTimeOffset.UtcNow);

            var handler = CreateHandler();

            var query = new PeriodicTransactionQuery(new GetPeriodicTransactionRequest
            {
                CategoryId = cateA
            });

            var result = await handler.Handle(query, default);

            result.Items.Should().HaveCount(1);
            result.Items.First().Category.Id.Should().Be(cateA);
        }

        // -------------------------------------------------------------
        // CASE 6 — Filter TypeOfPeriod
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByTypeOfPeriod()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateId = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);
            SetupCategory(cateId);

            await CreateEntity(userId, cateId, "Daily", true, DateTimeOffset.UtcNow);
            await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow);

            var handler = CreateHandler();

            var result = await handler.Handle(
                new PeriodicTransactionQuery(new GetPeriodicTransactionRequest
                {
                    TypeOfPeriod = TypeOfPeriodEnum.Daily
                }),
                default);

            result.Items.Should().HaveCount(1);
            result.Items.First().TypeOfPeriod.Should().Be("Daily");
        }

        // -------------------------------------------------------------
        // CASE 7 — Filter IsActive
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByActive()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateId = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);
            SetupCategory(cateId);

            await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow);
            await CreateEntity(userId, cateId, "Monthly", false, DateTimeOffset.UtcNow);

            var handler = CreateHandler();

            var result = await handler.Handle(
                new PeriodicTransactionQuery(new GetPeriodicTransactionRequest
                {
                    IsActive = true
                }), default);

            result.Items.Should().HaveCount(1);
            result.Items.First().IsActive.Should().BeTrue();
        }

        // -------------------------------------------------------------
        // CASE 8 — Order desc
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldOrderDescending_WhenRequested()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateId = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);
            SetupCategory(cateId);

            var e1 = await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow.AddDays(-5));
            var e2 = await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow);

            var handler = CreateHandler();

            var query = new PeriodicTransactionQuery(new GetPeriodicTransactionRequest
            {
                OrderByTransactionDateDesc = true
            });

            var result = await handler.Handle(query, default);

            result.Items.First().Id.Should().Be(e2.Id);
        }

        // -------------------------------------------------------------
        // CASE 9 — Pagination
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldPaginateCorrectly()
        {
            await ClearDatabaseAsync();

            Guid userId = Guid.NewGuid();
            Guid cateId = Guid.NewGuid();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(userId);
            SetupCategory(cateId);

            for (int i = 0; i < 15; i++)
                await CreateEntity(userId, cateId, "Monthly", true, DateTimeOffset.UtcNow.AddMinutes(-i));

            var handler = CreateHandler();

            var query = new PeriodicTransactionQuery(new GetPeriodicTransactionRequest
            {
                PageIndex = 2,
                PageSize = 10
            });

            var result = await handler.Handle(query, default);

            result.Items.Should().HaveCount(5);
            result.CurrentPage.Should().Be(2);
            result.TotalItems.Should().Be(15);
        }
    }
}
