namespace ExpenseAssistant.Tests.Application.Statistics
{
    public class TransactionCategoryStatisticQueryHandlerTests : BaseTest
    {
        private readonly TransactionCategoryStatisticQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly ILogger<TransactionCategoryStatisticQueryHandler> _logger;
        private readonly Guid _userId = Guid.NewGuid();

        public TransactionCategoryStatisticQueryHandlerTests()
        {
            _mockUser = new Mock<IUserContextService>();
            _logger = LoggerFactory.CreateLogger<TransactionCategoryStatisticQueryHandler>();

            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _handler = new TransactionCategoryStatisticQueryHandler(
                _mockUser.Object,
                UnitOfWork,
                _logger
            );
        }

        private TransactionCategoryStatisticQuery CreateQuery(
            string start = "01/01/2025",
            string end = "05/01/2025",
            PeriodType type = PeriodType.Daily,
            Guid? categoryId = null)
        {
            return new TransactionCategoryStatisticQuery(new TransactionCategoryStatisticRequest
            {
                StartDate = start,
                EndDate = end,
                PeriodType = type,
                CategoryId = categoryId
            });
        }

        // ===================================================
        // 1. Unauthorized
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            Func<Task> act = async () =>
                await _handler.Handle(CreateQuery(), default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // ===================================================
        // 2. Invalid date format
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenDateInvalid()
        {
            var q = new TransactionCategoryStatisticQuery(new TransactionCategoryStatisticRequest
            {
                StartDate = null,
                EndDate = "10/01/2025"
            });

            Func<Task> act = async () => await _handler.Handle(q, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidDateRange);
        }

        // ===================================================
        // 3. Invalid date range (start > end)
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenStartDateGreaterThanEndDate()
        {
            var q = CreateQuery("10/01/2025", "01/01/2025");

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(q, default));

            ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidDateRange);
        }

        // ===================================================
        // 4. Empty result
        // ===================================================
        [Fact]
        public async Task ShouldReturnEmpty_WhenNoTransactions()
        {
            var q = CreateQuery();

            var result = await _handler.Handle(q, default);
            var nullObject = new TransactionCategoryStatisticResponse();

            result.Total.Should().Be(0);
            result.Max.Should().Be(0);
            result.Average.Should().Be(0);
            result.Periods.Should().BeEmpty();
            result.Should().BeEquivalentTo(nullObject);
        }

        // ===================================================
        // 5. Daily split
        // ===================================================
        [Fact]
        public async Task ShouldSplitIntoDailyPeriods()
        {
            var cateId = Guid.NewGuid();
            var tran1 = TransactionFactory.CreateDefault(
                _userId,
                cateId,
                100,
                new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));
            var tran2 = TransactionFactory.CreateDefault(
                _userId,
                cateId,
                200,
                new DateTimeOffset(2025, 1, 2, 0, 0, 0, TimeSpan.Zero));

            await Context.Transactions.AddRangeAsync(tran1, tran2);
            await SaveAndClearAsync();

            var q = CreateQuery("01/01/2025", "03/01/2025", PeriodType.Daily, cateId);

            var result = await _handler.Handle(q, default);

            result.Periods.Should().HaveCount(3);
            result.Total.Should().Be(tran1.Amount + tran2.Amount);
            result.Average.Should().Be((tran1.Amount + tran2.Amount) / 3);
            result.Max.Should().Be(tran2.Amount);
        }

        // ===================================================
        // 6. Weekly split
        // ===================================================
        [Fact]
        public async Task ShouldSplitIntoWeeklyPeriods()
        {
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(
                _userId, Guid.NewGuid(), 100,
                new DateTimeOffset(2025, 1, 2, 0, 0, 0, TimeSpan.Zero)));

            await SaveAndClearAsync();

            var q = CreateQuery("01/01/2025", "20/01/2025", PeriodType.Weekly);

            var result = await _handler.Handle(q, default);

            result.Periods.Should().HaveCount(3);
        }

        // ===================================================
        // 7. Monthly split
        // ===================================================
        [Fact]
        public async Task ShouldSplitIntoMonthlyPeriods()
        {
            var tran = TransactionFactory.CreateDefault(
                _userId,
                Guid.NewGuid(),
                100000,
                new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero));

            await Context.Transactions.AddAsync(tran);
            await SaveAndClearAsync();

            var q = CreateQuery("01/01/2025", "31/03/2025", PeriodType.Monthly);

            var result = await _handler.Handle(q, default);

            result.Periods.Should().HaveCount(3);

            result.Periods[1].Total.Should().Be(100000); 
        }

        // ===================================================
        // 8. Should calculate totals
        // ===================================================
        [Fact]
        public async Task ShouldCalculateTotalCorrectly()
        {
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            var dateNow = now;

            var tran1 = TransactionFactory.CreateDefault(_userId, Guid.NewGuid(), 100, dateNow);
            var tran2 = TransactionFactory.CreateDefault(_userId, Guid.NewGuid(), 200, dateNow);

            await Context.Transactions.AddRangeAsync(tran1, tran2);
            await SaveAndClearAsync();

            var result = await _handler.Handle(CreateQuery(dateNow.AddDays(1).ToString("dd/MM/yyyy"), dateNow.AddDays(1).ToString("dd/MM/yyyy")), default);

            result.Total.Should().Be(300);
            result.Max.Should().Be(result.Total);
        }

        // ===================================================
        // 9. Should calculate max correctly
        // ===================================================
        [Fact]
        public async Task ShouldCalculateMaxCorrectly()
        {
            var t1 = TransactionFactory.CreateDefault(_userId, Guid.NewGuid(), 100,
                new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));

            var t2 = TransactionFactory.CreateDefault(_userId, Guid.NewGuid(), 500,
                new DateTimeOffset(2025, 1, 2, 0, 0, 0, TimeSpan.Zero));

            await Context.Transactions.AddRangeAsync(t1, t2);
            await SaveAndClearAsync();

            var result = await _handler.Handle(CreateQuery(), default);

            result.Max.Should().Be(500);
        }

        // ===================================================
        // 10. Grouping into correct periods
        // ===================================================
        [Fact]
        public async Task ShouldGroupTransactionsCorrectly()
        {
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));
            var d1 = now.AddDays(-1);
            var d2 = now;

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, Guid.NewGuid(), 100, d1.AddDays(-1)));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, Guid.NewGuid(), 200, d2.AddDays(-1)));

            await SaveAndClearAsync();

            var q = CreateQuery(
                d1.ToString("dd/MM/yyyy"),
                d2.ToString("dd/MM/yyyy"),
                PeriodType.Daily);

            var result = await _handler.Handle(q, default);

            result.Periods[0].Total.Should().Be(100);
            result.Periods[1].Total.Should().Be(200);
        }

        // ===================================================
        // 11. Should filter by categoryId
        // ===================================================
        [Fact]
        public async Task ShouldFilterByCategory()
        {
            var targetCate = Guid.NewGuid();
            var otherCate = Guid.NewGuid();;

            var d = DateTimeOffset.UtcNow.ToString("dd/MM/yyyy");

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, targetCate, 100));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, otherCate, 999));

            await SaveAndClearAsync();

            var q = CreateQuery(d, d, default,targetCate);

            var result = await _handler.Handle(q, default);

            result.Total.Should().Be(100);
        }
    }
}
