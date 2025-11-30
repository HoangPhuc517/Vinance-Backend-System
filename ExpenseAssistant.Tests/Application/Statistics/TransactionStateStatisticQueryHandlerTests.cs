namespace ExpenseAssistant.Tests.Application.Statistics
{
    public class TransactionStateStatisticQueryHandlerTests : BaseTest
    {
        private readonly TransactionStateStatisticQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCategory;
        private readonly ILogger<TransactionStateStatisticQueryHandler> _logger;
        private readonly Guid _userId = Guid.NewGuid();

        public TransactionStateStatisticQueryHandlerTests()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockCategory = new Mock<ICategoryUtil>();
            _logger = LoggerFactory.CreateLogger<TransactionStateStatisticQueryHandler>();

            _mockUser.Setup(u => u.GetUserId()).Returns(_userId);

            _handler = new TransactionStateStatisticQueryHandler(
                UnitOfWork,
                _logger,
                _mockUser.Object,
                _mockCategory.Object
            );
        }

        private TransactionStateStatisticQuery CreateQuery(
            string start = "01-01-2025",
            string end = "05-01-2025",
            State state = State.Expense)
        {
            return new TransactionStateStatisticQuery(new TransactionStateRequest
            {
                StartDate = start,
                EndDate = end,
                State = state
            });
        }

        // ===================================================
        // 1. Unauthorized
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenUserIdNull()
        {
            _mockUser.Setup(u => u.GetUserId()).Returns((Guid?)null);

            Func<Task> act = async () =>
                await _handler.Handle(CreateQuery(), default);

            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        // ===================================================
        // 2. Invalid date range
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenInvalidDateRange()
        {
            var query = CreateQuery("10/01/2025", "05/01/2025");

            Func<Task> act = async () =>
                await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(400);
        }

        // ===================================================
        // 3. Empty result
        // ===================================================
        [Fact]
        public async Task ShouldReturnEmpty_WhenNoTransactions()
        {
            var result = await _handler.Handle(CreateQuery(), default);

            var nullObject = new TransactionStateResponse();

            result.Total.Should().Be(0);
            result.CategoryTotal.Should().BeEmpty();
            result.Max.Should().Be(0);
            result.Should().BeEquivalentTo(nullObject);
        }

        // ===================================================
        // 4. Only Expense categories returned
        // ===================================================
        [Fact]
        public async Task ShouldReturnOnlyExpense_WhenStateIsExpense()
        {
            var cateExpense = Guid.NewGuid();
            var cateIncome = Guid.NewGuid();
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            var date = now;

            await Context.Transactions.AddAsync(
                TransactionFactory.CreateDefault(_userId, cateExpense, 100, date));

            await Context.Transactions.AddAsync(
                TransactionFactory.CreateDefault(_userId, cateIncome, 200, date));

            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cateExpense, new CategoryLookupResponse{ Id=cateExpense, Type="Expense" } },
                    { cateIncome, new CategoryLookupResponse{ Id=cateIncome, Type="Income" } }
                });

            var result = await _handler.Handle(CreateQuery(date.AddDays(1).ToString("dd/MM/yyyy"), date.AddDays(1).ToString("dd/MM/yyyy"), State.Expense), default);

            result.CategoryTotal.Should().HaveCount(1);
            result.CategoryTotal[0].AmountTotal.Should().Be(100);
        }

        // ===================================================
        // 5. Only Income categories returned
        // ===================================================
        [Fact]
        public async Task ShouldReturnOnlyIncome_WhenStateIsIncome()
        {
            var cateExpense = Guid.NewGuid();
            var cateIncome = Guid.NewGuid();

            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var date = now;

            await Context.Transactions.AddAsync(
                TransactionFactory.CreateDefault(_userId, cateExpense, 100, date));

            await Context.Transactions.AddAsync(
                TransactionFactory.CreateDefault(_userId, cateIncome, 200, date));

            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cateExpense, new CategoryLookupResponse{ Id=cateExpense, Type="Expense" } },
                    { cateIncome, new CategoryLookupResponse{ Id=cateIncome, Type="Income" } }
                });

            var result = await _handler.Handle(CreateQuery(date.AddDays(1).ToString("dd/MM/yyyy"), date.AddDays(1).ToString("dd/MM/yyyy"), State.Income), default);

            result.CategoryTotal.Should().HaveCount(1);
            result.CategoryTotal[0].AmountTotal.Should().Be(200);
        }

        // ===================================================
        // 6. Should calculate total correctly
        // ===================================================
        [Fact]
        public async Task ShouldCalculateTotalCorrectly()
        {
            var cate = Guid.NewGuid();

            // add one transaction today
            var day = DateTime.UtcNow.Day;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var date = now.ToString("dd/MM/yyyy");

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate, 100));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate, 200));
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cate, new CategoryLookupResponse{ Id=cate, Type="Expense" } }
                });

            var result = await _handler.Handle(CreateQuery(date, date), default);

            result.Total.Should().Be(300);
        }

        // ===================================================
        // 7. Should calculate Max correctly
        // ===================================================
        [Fact]
        public async Task ShouldCalculateMaxCorrectly()
        {
            var cate1 = Guid.NewGuid();
            var cate2 = Guid.NewGuid();

            // add one transaction today
            var day = DateTime.UtcNow.Day;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var date = now.ToString("dd/MM/yyyy");

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate1, 100));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate2, 400));
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cate1, new CategoryLookupResponse{ Id=cate1, Type="Expense" } },
                    { cate2, new CategoryLookupResponse{ Id=cate2, Type="Expense" } }
                });

            var result = await _handler.Handle(CreateQuery(date, date), default);

            result.Max.Should().Be(400);
        }

        // ===================================================
        // 8. Should calculate AveragePerDay correctly
        // ===================================================
        [Fact]
        public async Task ShouldCalculateAverageCorrectly()
        {
            var cate = Guid.NewGuid();

            // add one transaction today
            var day = DateTime.UtcNow.Day;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var date1 = now.ToString("dd/MM/yyyy");
            var date2 = now.AddDays(2).ToString("dd/MM/yyyy");

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate, 300));
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cate, new CategoryLookupResponse{ Id=cate, Type="Expense" } }
                });

            var result = await _handler.Handle(CreateQuery(date1, date2), default);

            result.Total.Should().Be(300);
            result.AveragePerDay.Should().Be(100);
        }

        // ===================================================
        // 9. Should count transactions correctly
        // ===================================================
        [Fact]
        public async Task ShouldCountTransactionsCorrectly()
        {
            var cate = Guid.NewGuid();

            // add one transaction today
            var day = DateTime.UtcNow.Day;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var date = now.ToString("dd/MM/yyyy");

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate, 50));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cate, 60));
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cate, new CategoryLookupResponse{ Id=cate, Type="Expense" } }
                });

            var result = await _handler.Handle(CreateQuery(date, date), default);

            result.TransactionCount.Should().Be(2);
        }
    }
}
