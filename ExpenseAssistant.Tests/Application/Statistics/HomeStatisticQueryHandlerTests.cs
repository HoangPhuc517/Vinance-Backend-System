namespace ExpenseAssistant.Tests.Application.Statistics
{
    public class HomeStatisticQueryHandlerTests : BaseTest
    {
        private readonly HomeStatisticQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCateUtil;
        private readonly Mock<IForecastService> _mockForecastService;
        private readonly ILogger<HomeStatisticQueryHandler> _logger;
        private readonly Mock<IEstimateCalculatorUltil> _calculatorUltil;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _expenseCate = Guid.NewGuid();
        private readonly Guid _incomeCate = Guid.NewGuid();

        public HomeStatisticQueryHandlerTests()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockCateUtil = new Mock<ICategoryUtil>();
            _mockForecastService = new Mock<IForecastService>();
            _calculatorUltil = new Mock<IEstimateCalculatorUltil>();
            _logger = LoggerFactory.CreateLogger<HomeStatisticQueryHandler>();

            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _calculatorUltil.Setup(x => x.GetEstimate(
                                It.IsAny<IUnitOfWork>(),
                                It.IsAny<DateTime>(),
                                It.IsAny<Guid>(),
                                It.IsAny<ICategoryUtil>(),
                                It.IsAny<IMapper>()
                            ))
                            .ReturnsAsync(() =>
                            {
                                var rnd = new Random();
                                var dict = new Dictionary<int, decimal>();

                                for (int i = 1; i <= 31; i++)
                                {
                                    var value = rnd.Next(10000, 300000);
                                    value = value - (value % 10); 
                                    dict[i] = value;
                                }

                                return dict;
                            });                

            _handler = new HomeStatisticQueryHandler(
                UnitOfWork,
                _mockUser.Object,
                _logger,
                Mapper,
                _mockCateUtil.Object,
                _calculatorUltil.Object,
                _mockForecastService.Object
            );
        }

        private void SetupCategoryUtil()
        {
            _mockCateUtil.Setup(c => c.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync((List<Guid> ids, Guid? _) =>
                    ids
                    .Distinct()
                    .ToDictionary(
                        id => id,
                        id => new CategoryLookupResponse
                        {
                            Id = id,
                            Name = id == _incomeCate ? "Income" : "Expense",
                            Icon = "icon",
                            Type = id == _incomeCate ? "Income" : "Expense"
                        }
                    ));
        }

        // ===============================
        // 1. Unauthorized
        // ===============================
        [Fact]
        public async Task ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            Func<Task> action = async () =>
                await _handler.Handle(new HomeStatisticQuery(), default);

            var ex = await Assert.ThrowsAsync<BaseException>(action);
            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // ===============================
        // 2. ShouldReturn TotalBalance
        // ===============================
        [Fact]
        public async Task ShouldReturn_TotalBalance()
        {
            var user = UserFactory.CreateDefault(_userId);

            await Context.Users.AddAsync(user);
            await SaveAndClearAsync();

            SetupCategoryUtil();

            var result = await _handler.Handle(new HomeStatisticQuery(), default);

            result.TotalBalance.Should().Be(user.Balance);
        }

        // ===============================
        // 3. ShouldReturn SavingGoals + SavingToday
        // ===============================
        [Fact]
        public async Task ShouldReturn_SavingGoals_And_SavingToday()
        {
            var user = UserFactory.CreateDefault(_userId);
            await Context.Users.AddAsync(user);

            var savingType = new SavingType { Id = Guid.NewGuid(), Name = "Monthly" };

            var saving = SavingGoalFactory.CreateActive(user, savingType, 10000000);
            saving.Id = Guid.NewGuid();

            await Context.SavingGoals.AddAsync(saving);


            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var tran = TransactionFactory.CreateWithSavingId(_userId, _expenseCate, saving.Id, 50000, now);
            await Context.Transactions.AddAsync(tran);

            await SaveAndClearAsync();

            SetupCategoryUtil();

            var result = await _handler.Handle(new HomeStatisticQuery(), default);

            result.SavingGoals.Should().HaveCount(1);
            result.SavingGoals[0].SavingToday.Should().Be(50000);
        }

        // ===============================
        // 4. ShouldCalculate Income + Expense of Month
        // ===============================
        [Fact]
        public async Task ShouldReturn_Income_And_Expense_ThisMonth()
        {
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var t1 = TransactionFactory.CreateDefault(_userId, _incomeCate, 300000, now);
            var t2 = TransactionFactory.CreateDefault(_userId, _expenseCate, 200000, now);

            await Context.Transactions.AddRangeAsync(t1, t2);
            await SaveAndClearAsync();

            SetupCategoryUtil();

            var result = await _handler.Handle(new HomeStatisticQuery(), default);

            result.IncomeThisMonth.Should().Be(300000);
            result.ExpenseThisMonth.Should().Be(200000);
        }

        // ===============================
        // 5. ShouldReturn CategoriesTop
        // ===============================
        [Fact]
        public async Task ShouldReturn_CategoriesTop()
        {
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            for (int i = 1; i <= 5; i++)
            {
                await Context.Transactions.AddAsync(
                    TransactionFactory.CreateDefault(_userId, _expenseCate, 10000 * i, now)
                );
            }

            await SaveAndClearAsync();

            SetupCategoryUtil();

            var result = await _handler.Handle(new HomeStatisticQuery(), default);

            result.CategoriesTops.Should().HaveCount(1);
            result.CategoriesTops[0].TotalAmount.Should().Be(150000);
        }

        // ===============================
        // 6. ShouldReturn Top 3 latest transactions
        // ===============================
        [Fact]
        public async Task ShouldReturn_Top3Transactions()
        {
            var list = TransactionFactory.CreateMany(_userId, _expenseCate, 10);
            await Context.Transactions.AddRangeAsync(list);
            await SaveAndClearAsync();

            SetupCategoryUtil();

            var result = await _handler.Handle(new HomeStatisticQuery(), default);

            result.ExpenseResponses.Should().HaveCount(3);

            var sorted = list.OrderByDescending(x => x.TransactionDate).Take(3).ToList();

            for (int i = 0; i < 3; i++)
            {
                result.ExpenseResponses[i].Amount.Should().Be(sorted[i].Amount);
            }
        }

        // ===============================
        // 7. ShouldReturn Chart
        // ===============================
        [Fact]
        public async Task ShouldReturn_Chart()
        {
            SetupCategoryUtil();

            var result = await _handler.Handle(new HomeStatisticQuery(), default);

            result.Chart.Should().NotBeEmpty();
            _calculatorUltil.Verify(x => x.GetEstimate(
                                      It.IsAny<IUnitOfWork>(),
                                      It.IsAny<DateTime>(),
                                      It.IsAny<Guid>(),
                                      It.IsAny<ICategoryUtil>(),
                                      It.IsAny<IMapper>()
                                   ), Times.Once);
        }
    }
}
