namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class UpdateExpenseCommandHandlerTest : BaseTest
    {
        private readonly UpdateExpenseCommandHandler _handler;

        private readonly Mock<IUserContextService> _mockUser = new();
        private readonly Mock<ICategoryUtil> _mockCategory = new();
        private readonly Mock<IBalanceUtil> _mockBalance = new();
        private readonly Mock<IEventPublisher> _mockEventPublisher = new();
        private readonly ILogger<UpdateExpenseCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _expenseId = Guid.NewGuid();
        private readonly Guid _categoryId = Guid.NewGuid();

        public UpdateExpenseCommandHandlerTest()
        {
            _mockUser.Setup(x => x.GetUserId()).Returns(_userId);
            _logger = LoggerFactory.CreateLogger<UpdateExpenseCommandHandler>();

            _handler = new UpdateExpenseCommandHandler(
                UnitOfWork,
                Mapper,
                _mockCategory.Object,
                _mockUser.Object,
                _logger,
                _mockBalance.Object,
                _mockEventPublisher.Object
            );
        }

        // -------------------------------------------------------------
        // Helpers
        // -------------------------------------------------------------
        private async Task<Transaction> AddExpense(decimal amount, DateTimeOffset date, Guid? userOverride = null)
        {
            var tran = new Transaction
            {
                Id = _expenseId,
                UserId = userOverride ?? _userId,
                Amount = amount,
                TransactionDate = date,
                CategoryId = _categoryId
            };

            await Context.Transactions.AddAsync(tran);
            await SaveAndClearAsync();

            return tran;
        }

        private async Task<Event> AddEvent(DateTimeOffset start, DateTimeOffset end)
        {
            var ev = new Event
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                Status = EventStatus.Active.ToString(),
                Amount = 1000000,
                StartDate = start,
                EndDate = end
            };

            await Context.Events.AddAsync(ev);
            await SaveAndClearAsync();

            return ev;
        }

        private async Task<SavingGoal> AddSavingGoal()
        {
            var sg = new SavingGoal
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                Status = SavingGoalStatus.Active.ToString(),
                AmountAvailable = 0,
                TargetAmount = 1000000
            };

            await Context.SavingGoals.AddAsync(sg);
            await SaveAndClearAsync();

            return sg;
        }

        private UpdateExpenseRequest MakeRequest(decimal amount, DateTime date)
        {
            return new UpdateExpenseRequest
            {
                Amount = amount,
                TransactionDate = date.ToString("dd/MM/yyyy"),
                Note = "updated"
            };
        }

        // -------------------------------------------------------------
        // 1. Transaction không tồn tại
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenTransactionNotFound()
        {
            var req = new UpdateExpenseRequest
            {
                Amount = 10,
                TransactionDate = "01/01/2024"
            };

            var command = new UpdateExpenseCommand(req, _expenseId);

            await FluentActions
                .Invoking(() => _handler.Handle(command, default))
                .Should()
                .ThrowAsync<BaseException>()
                .Where(ex => ex.ErrorCode == StatusCodes.Status404NotFound);
        }

        // -------------------------------------------------------------
        // 2. Transaction không thuộc user
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenTransactionNotBelongToUser()
        {
            await AddExpense(100, DateTimeOffset.UtcNow, userOverride: Guid.NewGuid());

            var req = MakeRequest(200, DateTime.UtcNow);

            var command = new UpdateExpenseCommand(req, _expenseId);

            await FluentActions
                .Invoking(() => _handler.Handle(command, default))
                .Should()
                .ThrowAsync<BaseException>()
                .Where(ex => ex.ErrorCode == StatusCodes.Status403Forbidden);
        }

        // -------------------------------------------------------------
        // 3. Thay đổi Amount & Date — Có Event — Ngày hợp lệ
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdate_WhenEvent_ValidNewDate()
        {
            var oldDate = DateTimeOffset.UtcNow.AddDays(-2);
            var expense = await AddExpense(100, oldDate);

            var ev = await AddEvent(oldDate.AddDays(-1), oldDate.AddDays(5));

            expense.EventId = ev.Id;
            Context.Update(expense);
            await SaveAndClearAsync();

            var req = MakeRequest(150, oldDate.AddDays(1).Date);

            var command = new UpdateExpenseCommand(req, _expenseId);

            _mockCategory.Setup(x => x.GetCategoryAsync(_categoryId))
                         .ReturnsAsync(new CategoryLookupResponse
                         {
                             Id = _categoryId,
                             Type = "Expense"
                         });

            var result = await _handler.Handle(command, default);

            result.Should().BeTrue();
        }

        // -------------------------------------------------------------
        // 3.1.2. Có Event — Ngày KHÔNG hợp lệ
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenEvent_InvalidNewDate()
        {
            var oldDate = DateTimeOffset.UtcNow.AddDays(-1);
            var expense = await AddExpense(100, oldDate);

            var ev = await AddEvent(oldDate.AddDays(-2), oldDate.AddDays(-1));

            expense.EventId = ev.Id;
            Context.Update(expense);
            await SaveAndClearAsync();

            var req = MakeRequest(150, oldDate.AddDays(-5).Date);

            var command = new UpdateExpenseCommand(req, _expenseId);

            _mockCategory.Setup(x => x.GetCategoryAsync(_categoryId))
                         .ReturnsAsync(new CategoryLookupResponse
                         {
                             Id = _categoryId,
                             Type = "Expense",
                         });

            await FluentActions.Invoking(() => _handler.Handle(command, default))
                .Should()
                .ThrowAsync<BaseException>();
        }

        // -------------------------------------------------------------
        // 3.2. SavingGoal — Ngày hợp lệ
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateSavingGoal_WhenValidDate()
        {
            var oldDate = DateTimeOffset.UtcNow.AddDays(-1);
            var expense = await AddExpense(100, oldDate);

            var saving = await AddSavingGoal();
            saving.StartDate = oldDate.AddDays(-1);
            saving.EndDate = oldDate.AddDays(5);

            expense.SavingGoalId = saving.Id;
            Context.Update(expense);
            await SaveAndClearAsync();

            var req = MakeRequest(130, oldDate.AddDays(1).Date);

            var command = new UpdateExpenseCommand(req, _expenseId);

            _mockCategory.Setup(x => x.GetCategoryAsync(_categoryId))
                         .ReturnsAsync(new CategoryLookupResponse
                         {
                             Id = _categoryId,
                             Type = "Expense"
                         });

            var result = await _handler.Handle(command, default);

            result.Should().BeTrue();

            var updatedSaving = await Context.SavingGoals.FirstAsync();
            updatedSaving.AmountAvailable.Should().Be(30);
        }

        // -------------------------------------------------------------
        // 5. Update thành công — KHÔNG đổi Amount & Date
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdate_WhenAmountAndDateNotChanged()
        {
            // add one transaction today
            var day = DateTime.UtcNow.Day - 1;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var oldDate = DateTimeOffset.UtcNow.Date;
            await AddExpense(100, oldDate);

            var req = MakeRequest(100, oldDate);

            var command = new UpdateExpenseCommand(req, _expenseId);

            _mockCategory.Setup(x => x.GetCategoryAsync(_categoryId))
                         .ReturnsAsync(new CategoryLookupResponse
                         {
                             Id = _categoryId,
                             Type = "Expense"
                         });

            var result = await _handler.Handle(command, default);

            result.Should().BeTrue();
        }
    }
}
