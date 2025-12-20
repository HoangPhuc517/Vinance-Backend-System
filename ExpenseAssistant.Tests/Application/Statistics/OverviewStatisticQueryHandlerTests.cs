namespace ExpenseAssistant.Tests.Application.Statistics
{
    public class OverviewStatisticQueryHandlerTests : BaseTest
    {
        private readonly OverviewStatisticQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCategory;
        private readonly ILogger<OverviewStatisticQueryHandler> _logger;
        private readonly Guid _userId = Guid.NewGuid();

        public OverviewStatisticQueryHandlerTests()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockCategory = new Mock<ICategoryUtil>();
            _logger = LoggerFactory.CreateLogger<OverviewStatisticQueryHandler>();

            _mockUser.Setup(u => u.GetUserId()).Returns(_userId);

            _handler = new OverviewStatisticQueryHandler(
                UnitOfWork,
                _logger,
                _mockUser.Object,
                _mockCategory.Object,
                Mapper
            );
        }

        private OverviewStatisticQuery CreateQuery(
            string start = "01/01/2025",
            string end = "10/01/2025",
            PeriodType type = PeriodType.Daily)
        {
            return new OverviewStatisticQuery(new OverviewRequest
            {
                StartDate = start,
                EndDate = end,
                PeriodType = type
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

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // ===================================================
        // 2. StartDate or EndDate null
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenDateMissing()
        {
            var query = new OverviewStatisticQuery(new OverviewRequest
            {
                StartDate = null,
                EndDate = "10/01/2025",
                PeriodType = PeriodType.Daily
            });

            Func<Task> act = async () => await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(400);
        }

        // ===================================================
        // 3. Invalid date range (start > end)
        // ===================================================
        [Fact]
        public async Task ShouldThrow_WhenStartDateGreaterThanEndDate()
        {
            var query = CreateQuery("01/02/2025", "01/01/2025");

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, default));

            ex.ErrorCode.Should().Be(400);
            ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidDateRange);
        }

        // ===================================================
        // 4. Empty results
        // ===================================================
        [Fact]
        public async Task ShouldReturnEmpty_WhenNoTransactions()
        {
            var query = CreateQuery();

            var nullObject = new OverviewResponse();

            var result = await _handler.Handle(query, default);

            result.IncomeTotal.Should().Be(0);
            result.ExpenseTotal.Should().Be(0);
            result.Periods.Should().NotBeNull();
            result.Should().BeEquivalentTo(nullObject);
        }

        // ===================================================
        // 5. Daily split
        // ===================================================
        [Fact]
        public async Task ShouldSplitIntoDailyPeriods()
        {
            // Arrange
            _mockUser.Setup(u => u.GetUserId()).Returns(_userId);

            var cateId = Guid.NewGuid();

            var query = CreateQuery("01/01/2025", "05/01/2025", PeriodType.Daily);

            var tran = TransactionFactory.CreateDefault(
                _userId,
                cateId,
                100000,
                new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));

            await Context.Transactions.AddAsync(tran);
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                         .ReturnsAsync((List<Guid> ids, Guid _) =>
                         {
                             return new Dictionary<Guid, CategoryLookupResponse>
                             {
                                 {
                                     cateId,
                                     new CategoryLookupResponse
                                     {
                                         Id = cateId,
                                         Name = "HaHa",
                                         Type = CategoryType.TransferSaving.ToString()
                                     }
                                 }
                             };
                         });


            var result = await _handler.Handle(query, default);

            result.Periods.Should().HaveCount(5);
            result.Periods[0].StartDate.UtcDateTime.Date.Should().Be(new DateTime(2024, 12, 31));
            result.Periods[4].StartDate.UtcDateTime.Date.Should().Be(new DateTime(2025, 1, 4));

        }

        // ===================================================
        // 6. Weekly split
        // ===================================================
        [Fact]
        public async Task ShouldSplitIntoWeeklyPeriods()
        {
            var cateId = Guid.NewGuid();

            var t = TransactionFactory.CreateDefault(
                    _userId,
                    cateId,
                    100000,
                    new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));

            await Context.Transactions.AddAsync(t);
            await SaveAndClearAsync();

            var query = CreateQuery("01/01/2025", "20/01/2025", PeriodType.Weekly);

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                         .ReturnsAsync((List<Guid> ids, Guid _) =>
                         {
                             return new Dictionary<Guid, CategoryLookupResponse>
                             {
                                 {
                                     cateId,
                                     new CategoryLookupResponse
                                     {
                                         Id = cateId,
                                         Name = "HaHa",
                                         Type = CategoryType.TransferSaving.ToString()
                                     }
                                 }
                             };
                         });

            var result = await _handler.Handle(query, default);

            result.Periods.Should().HaveCount(3);
        }

        // ===================================================
        // 7. Monthly split
        // ===================================================
        [Fact]
        public async Task ShouldSplitIntoMonthlyPeriods()
        {
            _mockUser.Setup(u => u.GetUserId()).Returns(_userId);

            var cateIncome = DefaultCategoryFactory.CreateIncome("Income");
            await Context.DefaultCategories.AddAsync(cateIncome);

            var tranDate = new DateTimeOffset(2025, 2, 10, 0, 0, 0, TimeSpan.Zero);

            var t = TransactionFactory.CreateDefault(
                _userId,
                cateIncome.Id,
                100000,
                tranDate
            );

            await Context.Transactions.AddAsync(t);
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
               .ReturnsAsync((List<Guid> ids, Guid userId) =>
               {
                   var dict = new Dictionary<Guid, CategoryLookupResponse>();

                   if (ids.Contains(cateIncome.Id))
                   {
                       dict[cateIncome.Id] = new CategoryLookupResponse
                       {
                           Id = cateIncome.Id,
                           Name = cateIncome.Name,
                           Type = cateIncome.Type,
                           IsPersonal = false,
                       };
                   }

                   return dict;
               });

            var query = CreateQuery("01/01/2025", "31/03/2025", PeriodType.Monthly);

            var result = await _handler.Handle(query, default);

            result.Periods.Should().HaveCount(3);

            result.Periods[0].StartDate.Date.Should().Be(new DateTime(2025, 1, 1).AddDays(-1));
            result.Periods[1].StartDate.Date.Should().Be(new DateTime(2025, 2, 1).AddDays(-1));
            result.Periods[2].StartDate.Date.Should().Be(new DateTime(2025, 3, 1).AddDays(-1));

            var periodFeb = result.Periods[1];
            periodFeb.Income.Should().Be(100000);
        }

        // ===================================================
        // 8. Should calculate totals correctly
        // ===================================================
        [Fact]
        public async Task ShouldCalculateTotalsCorrectly()
        {
            var cateIncome = Guid.NewGuid();
            var cateExpense = Guid.NewGuid();

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cateIncome, 100));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cateExpense, 200));
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cateIncome,  new CategoryLookupResponse{ Id=cateIncome, Type="Income" } },
                    { cateExpense, new CategoryLookupResponse{ Id=cateExpense, Type="Expense" } }
                });

            var request = new OverviewStatisticQuery(new OverviewRequest
            {
                StartDate = DateTime.UtcNow.AddDays(-5).ToString("dd/MM/yyyy"),
                EndDate = DateTime.UtcNow.AddDays(1).ToString("dd/MM/yyyy"),
                PeriodType = PeriodType.Daily,
            });

            var result = await _handler.Handle(request, default);

            result.IncomeTotal.Should().Be(100);
            result.ExpenseTotal.Should().Be(200);
        }

        // ===================================================
        // 9. Should compute max values
        // ===================================================
        [Fact]
        public async Task ShouldCalculateMaxValues()
        {
            var cateIncome = Guid.NewGuid();

            var t1 = TransactionFactory.CreateDefault(_userId, cateIncome, 100);
            var t2 = TransactionFactory.CreateDefault(_userId, cateIncome, 400);

            await Context.Transactions.AddRangeAsync(t1, t2);
            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cateIncome, new CategoryLookupResponse{ Id=cateIncome, Type="Income" } }
                });

            var startDate = DateTime.UtcNow.AddDays(-5).ToString("dd/MM/yyyy");
            var endDate = DateTime.UtcNow.AddDays(1).ToString("dd/MM/yyyy");

            var result = await _handler.Handle(CreateQuery(startDate, endDate), default);

            result.MaxIncome.Should().Be(500);
        }

        // ===================================================
        // 10. Should distribute values into correct periods
        // ===================================================
        [Fact]
        public async Task ShouldGroupTransactionsIntoCorrectPeriods()
        {
            var cateExpense = Guid.NewGuid();

            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var startDate = now.AddDays(-1);
            var endDate = now;

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cateExpense, 100, startDate.AddDays(-1)));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cateExpense, 200, endDate.AddDays(-1)));

            await SaveAndClearAsync();

            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { cateExpense, new CategoryLookupResponse{ Id=cateExpense, Type="Expense" } }
                });

            var result = await _handler.Handle(
                CreateQuery(startDate.ToString("dd/MM/yyyy"), endDate.ToString("dd/MM/yyyy"), PeriodType.Daily),
                default);

            result.Periods[0].Expense.Should().Be(100);
            result.Periods[1].Expense.Should().Be(200);
        }

        // ===================================================
        // Helper
        // ===================================================
        private void SetupMockCategoryDefault()
        {
            _mockCategory.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
               .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>());
        }
    }
}
