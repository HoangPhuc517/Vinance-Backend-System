namespace ExpenseAssistant.Tests.Application.PeriodicTransactions
{
    public class CreatePeriodicTransactionCommandHandlerTest : BaseTest
    {
        private readonly Mock<IUserContextService> _mockUserContext;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly Mock<IPeriodicTransationUtil> _mockPeriodicTransactionUtil;
        private readonly ILogger<CreatePeriodicTransactionCommandHandler> _logger;

        private readonly CreatePeriodicTransactionCommandHandler _handler;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _cateId = Guid.NewGuid();

        public CreatePeriodicTransactionCommandHandlerTest()
        {
            _mockUserContext = new Mock<IUserContextService>();
            _mockCategoryUtil = new Mock<ICategoryUtil>();
            _mockPeriodicTransactionUtil = new Mock<IPeriodicTransationUtil>(); 
            _logger = CreateLogger<CreatePeriodicTransactionCommandHandler>();

            _mockUserContext.Setup(x => x.GetUserId())
                            .Returns(_userId);

            _handler = new CreatePeriodicTransactionCommandHandler(
                UnitOfWork,
                Mapper,
                _mockUserContext.Object,
                _logger,
                _mockCategoryUtil.Object,
                _mockPeriodicTransactionUtil.Object
            );
        }

        private CreatePeriodicTransactionCommand CreateValidCommand()
        {
            return new CreatePeriodicTransactionCommand(
                new PeriodicTransactionRequest
                {
                    Note = "Test Note",
                    Amount = 100000,
                    TransactionDate = DateTime.UtcNow.AddDays(1).ToString("dd/MM/yyyy"),
                    EndDate = DateTime.UtcNow.AddDays(5).ToString("dd/MM/yyyy"),
                    NumberOfPeriods = 1,
                    TypeOfPeriod = TypeOfPeriodEnum.Monthly,
                    CategoryId = _cateId,
                });
        }

        // ---------------------------------------------------------------------
        // CASE 1 — SUCCESS
        // ---------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreatePeriodicTransaction_Successfully()
        {
            await ClearDatabaseAsync();

            var command = CreateValidCommand();

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>
                             {
                                 new CategoryLookupResponse
                                 {
                                     Id = _cateId,
                                     Type = "Expense",
                                     Name = "Test"
                                 }
                             });                      

            await _handler.Handle(command, default);

            var tran = Context.PeriodicTransactions.FirstOrDefault();
            tran.Should().NotBeNull();
            tran.UserId.Should().Be(_userId);
            tran.CategoryId.Should().Be(_cateId);
            tran.Note.Should().Be("Test Note");
        }

        // ---------------------------------------------------------------------
        // CASE 2 — INVALID DATE (transactionDate >= endDate)
        // ---------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenInvalidDate()
        {
            var command = CreateValidCommand();

            command.PeriodicTransactionRequest.TransactionDate = DateTime.UtcNow.AddDays(5).ToString("dd/MM/yyyy");
            command.PeriodicTransactionRequest.EndDate = DateTime.UtcNow.AddDays(1).ToString("dd/MM/yyyy");

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidPeriodicTransactionDate);
        }

        // ---------------------------------------------------------------------
        // CASE 3 — BOTH END DATE + REPETITIONS
        // ---------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenBothEndDateAndRepetitions()
        {
            var command = CreateValidCommand();
            command.PeriodicTransactionRequest.NumberOfRepetitions = 5;

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageOnlyEndDateOrNumberOfRepetitions);
        }

        // ---------------------------------------------------------------------
        // CASE 4 — USER NULL
        // ---------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserNull()
        {
            _mockUserContext.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var command = CreateValidCommand();

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }

        // ---------------------------------------------------------------------
        // CASE 5 — DUPLICATE
        // ---------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateExists()
        {
            await ClearDatabaseAsync();

            var command = CreateValidCommand();
            var param = command.PeriodicTransactionRequest;

            // Insert exact duplicate
            Context.PeriodicTransactions.Add(new PeriodicTransaction
            {
                UserId = _userId,
                CategoryId = _cateId,
                Note = param.Note,
                Amount = param.Amount,
                TransactionDate = DateTimeHelper.ParseToUtc(param.TransactionDate).Value,
                EndDate = DateTimeHelper.ParseToUtc(param.EndDate),
                NumberOfPeriods = param.NumberOfPeriods,
                NumberOfRepetitions = param.NumberOfRepetitions,
                TypeOfPeriod = param.TypeOfPeriod.ToString(),
                DeletedTime = null
            });

            await SaveAndClearAsync();

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>
                             {
                         new CategoryLookupResponse { Id = _cateId, Type = "Expense", Name = "Test" }
                             });

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(409);
        }

        // ---------------------------------------------------------------------
        // CASE 6 — CATEGORY INVALID
        // ---------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryInvalid()
        {
            var command = CreateValidCommand();

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>());

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidCategory);
        }
    }
}
