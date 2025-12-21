namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class ExpenseDetailQueryHandlerTest : BaseTest
    {
        private readonly ExpenseDetailQueryHandler _handler;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly ILogger<ExpenseDetailQueryHandler> _logger;
        private readonly Mock<IRsaService> _mockRsaServce;

        private readonly Guid _categoryId = Guid.NewGuid();
        private readonly Guid _expenseId = Guid.NewGuid();

        public ExpenseDetailQueryHandlerTest()
        {
            _mockCategoryUtil = new Mock<ICategoryUtil>();
            _mockRsaServce = new Mock<IRsaService>();
            _logger = LoggerFactory.CreateLogger<ExpenseDetailQueryHandler>();

            _handler = new ExpenseDetailQueryHandler(
                UnitOfWork,
                Mapper,
                _mockCategoryUtil.Object,
                _logger,
                _mockRsaServce.Object
            );
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_NotFound_WhenTransactionDoesNotExist()
        {
            var query = new ExpenseDetailQuery(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnDetail_WhenTransactionExists()
        {
            // Arrange
            var tran = TransactionFactory.CreateDefault(Guid.NewGuid(), _categoryId, 100, DateTimeOffset.UtcNow);
            tran.Id = _expenseId;

            await Context.Transactions.AddAsync(tran);
            await SaveAndClearAsync();

            var cateLookupResult = new CategoryLookupResponse
            {
                Id = _categoryId,
                Name = "Food",
                Icon = Guid.NewGuid().ToString(),
                Type = "Expense"
            };

            _mockCategoryUtil.Setup(x => x.GetCategoryAsync(_categoryId))
                             .ReturnsAsync(cateLookupResult);

            var query = new ExpenseDetailQuery(_expenseId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(_expenseId);
            result.Amount.Should().Be(tran.Amount);
            result.Category.Name.Should().Be(cateLookupResult.Name);
            result.Category.Icon.Should().Be(cateLookupResult.Icon);
            result.Category.Type.Should().Be(cateLookupResult.Type);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnDefaultCategory_WhenCategoryNotFound()
        {
            var tran = TransactionFactory.CreateDefault(Guid.NewGuid(), _categoryId, 200);
            tran.Id = _expenseId;

            await Context.Transactions.AddAsync(tran);
            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoryAsync(_categoryId))
                !.ReturnsAsync((CategoryLookupResponse?)null);

            var query = new ExpenseDetailQuery(_expenseId);

            var result = await _handler.Handle(query, default);

            result.Category.Name.Should().Be("Không xác định");
            result.Category.Icon.Should().BeNull();
            result.Category.Type.Should().BeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldIncludeInvoiceBase64_WhenInvoiceExists()
        {
            var tran = TransactionFactory.CreateDefault(Guid.NewGuid(), _categoryId, 300);
            tran.Id = _expenseId;

            var invoice = new Invoice
            {
                ImageByte = new byte[] { 1, 2, 3, 4 },
                Type = "image/png",
                TransactionId = tran.Id,
                AESKey = ""
            };

            tran.Invoice = invoice;

            await Context.Transactions.AddAsync(tran);
            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoryAsync(_categoryId))
                .ReturnsAsync(new CategoryLookupResponse
                {
                    Id = _categoryId,
                    Name = "Bills",
                    Icon = Guid.NewGuid().ToString(),
                    Type = "Expense"
                });

            var query = new ExpenseDetailQuery(_expenseId);

            var result = await _handler.Handle(query, default);

            result.InvoiceBase64.Should().NotBeNull();
            result.InvoiceBase64.Should().StartWith("data:image/png;base64,");
        }
    }
}
