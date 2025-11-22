using ExpenseAssistant.Application.Queries.Expense;

namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class ExpenseListQueryHandlerTests : BaseTest
    {
        private readonly ExpenseListQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly ILogger<ExpenseListQueryHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _cateId = Guid.NewGuid();

        public ExpenseListQueryHandlerTests()
        {
            _mockUser = new Mock<IUserContextService>();
            _mockCategoryUtil = new Mock<ICategoryUtil>();
            _logger = LoggerFactory.CreateLogger<ExpenseListQueryHandler>();

            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);

            _handler = new ExpenseListQueryHandler(
                UnitOfWork,
                Mapper,
                _mockCategoryUtil.Object,
                _mockUser.Object,
                _logger
            );
        }

        // ===============================
        // 1. Unauthorized
        // ===============================
        [Fact]
        public async Task ShouldThrow_WhenUserIdNull()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var query = new ExpenseListQuery(new ExpenseRequest());

            Func<Task> action = async () => await _handler.Handle(query, default);

            await action.Should().ThrowAsync<BaseException>()
                .Where(x => x.ErrorCode == 401);
        }

        // ===============================
        // 2. Invalid date range
        // ===============================
        [Fact]
        public async Task ShouldThrow_WhenStartDateGreaterThanEndDate()
        {
            var req = new ExpenseRequest
            {
                StartDate = "10/01/2025",
                EndDate = "01/01/2025"
            };

            var query = new ExpenseListQuery(req);

            var ex = await Assert.ThrowsAsync<BaseException>(() => _handler.Handle(query, default));
            ex.ErrorCode.Should().Be(400);
            ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidDateRange);
        }

        // ===============================
        // 3. Empty result
        // ===============================
        [Fact]
        public async Task ShouldReturnEmpty_WhenNoTransactions()
        {
            var query = new ExpenseListQuery(new ExpenseRequest());

            var result = await _handler.Handle(query, default);

            result.PaginatedTransactionList.Items.Should().BeEmpty();
        }

        // ===============================
        // 4. MinAmount/MaxAmount filter
        // ===============================
        [Fact]
        public async Task ShouldFilterByAmount()
        {
            var t1 = TransactionFactory.CreateDefault(_userId, _cateId, amount: 50);
            var t2 = TransactionFactory.CreateDefault(_userId, _cateId, amount: 100);
            var t3 = TransactionFactory.CreateDefault(_userId, _cateId, amount: 200);

            await Context.Transactions.AddRangeAsync(t1, t2, t3);
            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), null))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                { _cateId, new CategoryLookupResponse{ Id=_cateId, Type="Expense", Name="Test" } }
                });

            var req = new ExpenseRequest { MinAmount = 100 };
            var query = new ExpenseListQuery(req);

            var result = await _handler.Handle(query, default);

            var all = result.PaginatedTransactionList.Items.SelectMany(x => x.Expenses).ToList();

            all.Should().HaveCount(2);
            all.Should().OnlyContain(x => x.Amount >= 100);
        }

        // ===============================
        // 5. Keyword filter
        // ===============================
        [Fact]
        public async Task ShouldFilterByKeyword()
        {
            var t1 = TransactionFactory.CreateDefault(_userId, _cateId);
            t1.Note = "Buy food";

            var t2 = TransactionFactory.CreateDefault(_userId, _cateId);
            t2.Note = "Pay electricity";

            await Context.Transactions.AddRangeAsync(t1, t2);
            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), null))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                { _cateId, new CategoryLookupResponse{ Id=_cateId, Type="Expense", Name="Test" } }
                });

            var req = new ExpenseRequest { Keyword = "food" };
            var query = new ExpenseListQuery(req);

            var result = await _handler.Handle(query, default);

            var all = result.PaginatedTransactionList.Items.SelectMany(x => x.Expenses).ToList();

            all.Should().HaveCount(1);
            all.Single().Note.Should().Contain("food");
        }

        // ===============================
        // 6. CategoryType filter
        // ===============================
        [Fact]
        public async Task ShouldFilterByCategoryType()
        {
            var cateIncome = Guid.NewGuid();
            var cateExpense = Guid.NewGuid();

            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cateIncome, 100));
            await Context.Transactions.AddAsync(TransactionFactory.CreateDefault(_userId, cateExpense, 200));
            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), null))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                { cateIncome, new CategoryLookupResponse{ Id=cateIncome, Type="Income", Name="Salary" } },
                { cateExpense, new CategoryLookupResponse{ Id=cateExpense, Type="Expense", Name="Food" } }
                });

            var req = new ExpenseRequest { CategoryType = CategoryType.Income };
            var query = new ExpenseListQuery(req);

            var result = await _handler.Handle(query, default);

            var all = result.PaginatedTransactionList.Items.SelectMany(x => x.Expenses).ToList();

            all.Should().HaveCount(1);
            all.Single().Category.Type.Should().Be("Income");
        }

        // ===============================
        // 7. Pagination
        // ===============================
        [Fact]
        public async Task ShouldPaginateCorrectly()
        {
            var list = TransactionFactory.CreateMany(_userId, _cateId, 20);
            await Context.Transactions.AddRangeAsync(list);
            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), null))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                { _cateId, new CategoryLookupResponse{ Id=_cateId, Type="Expense", Name="Food" } }
                });

            var req = new ExpenseRequest { PageNumber = 2, PageSize = 5 };
            var query = new ExpenseListQuery(req);

            var result = await _handler.Handle(query, default);

            result.PaginatedTransactionList.Items.Should().HaveCount(5);
        }
    }
}
