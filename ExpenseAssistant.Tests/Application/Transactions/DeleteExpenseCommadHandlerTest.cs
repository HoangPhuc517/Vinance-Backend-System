namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class DeleteExpenseCommandHandlerTest : BaseTest
    {
        private readonly DeleteExpenseCommadHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly Mock<IBalanceUtil> _mockBalanceUtil;
        private readonly Mock<IBackgroundTaskQueue> _mockBackgroundTaskQueue;
        private readonly Mock<IServiceScopeFactory> _mockServiceScopeFactory;
        private readonly ILogger<DeleteExpenseCommadHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _categoryId = Guid.NewGuid();

        public DeleteExpenseCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();
            _mockCategoryUtil = MockingHelper.CreateMock<ICategoryUtil>();
            _mockBalanceUtil = MockingHelper.CreateMock<IBalanceUtil>();
            _mockBackgroundTaskQueue = MockingHelper.CreateMock<IBackgroundTaskQueue>();
            _mockServiceScopeFactory = MockingHelper.CreateMock<IServiceScopeFactory>();

            _mockUser.SetupReturn(x => x.GetUserId(), _userId);

            _logger = LoggerFactory.CreateLogger<DeleteExpenseCommadHandler>();

            _handler = new DeleteExpenseCommadHandler(
                UnitOfWork,
                _logger,
                _mockUser.Object,
                _mockCategoryUtil.Object,
                _mockBalanceUtil.Object,
                _mockBackgroundTaskQueue.Object,
                _mockServiceScopeFactory.Object
            );
        }

        // -------------------------
        // Helpers
        // -------------------------
        private void SetupCategory(string type = "Expense")
        {
            var cate = new CategoryLookupResponse
            {
                Id = _categoryId,
                Name = "Cate",
                Type = type
            };

            _mockCategoryUtil.Setup(x => x.GetCategoryAsync(_categoryId))
                             .ReturnsAsync(cate);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.SetupReturn(x => x.GetUserId(), null);

            var command = new DeleteExpenseCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(command, default);

            (await act.Should().ThrowAsync<BaseException>())
                .Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenExpenseNotFound()
        {
            var command = new DeleteExpenseCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(command, default);

            (await act.Should().ThrowAsync<BaseException>())
                .Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenExpenseUserMismatch()
        {
            var expense = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(), // Different user
                CategoryId = _categoryId,
                Amount = 100,
                TransactionDate = DateTimeOffset.UtcNow
            };

            await Context.Transactions.AddAsync(expense);
            await SaveAndClearAsync();

            var command = new DeleteExpenseCommand(expense.Id);

            Func<Task> act = async () => await _handler.Handle(command, default);

            (await act.Should().ThrowAsync<BaseException>())
                .Which.ErrorCode.Should().Be(StatusCodes.Status403Forbidden);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDecreaseSavingGoal_WhenExpenseHasSavingGoal()
        {
            SetupCategory("Expense");

            var savingGoal = new SavingGoal
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                AmountAvailable = 300,
                Status = SavingGoalStatus.Active.ToString()
            };

            var expense = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                CategoryId = _categoryId,
                Amount = 100,
                SavingGoalId = savingGoal.Id,
                TransactionDate = DateTimeOffset.UtcNow
            };

            await Context.SavingGoals.AddAsync(savingGoal);
            await Context.Transactions.AddAsync(expense);
            await SaveAndClearAsync();

            var command = new DeleteExpenseCommand(expense.Id);

            await _handler.Handle(command, default);

            var updated = await Context.SavingGoals.FindAsync(savingGoal.Id);
            updated!.AmountAvailable.Should().Be(200); // 300 - 100
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldAdjustBalance_OnDelete()
        {
            SetupCategory("Expense");

            var expense = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                CategoryId = _categoryId,
                Amount = 50,
                TransactionDate = DateTimeOffset.UtcNow
            };

            await Context.Transactions.AddAsync(expense);
            await SaveAndClearAsync();

            var command = new DeleteExpenseCommand(expense.Id);

            _mockBalanceUtil
                .Setup(x => x.AdjustBalanceAsync(_userId, 50, BalanceEnum.Plus))
                .Returns(Task.CompletedTask);

            await _handler.Handle(command, default);

            _mockBalanceUtil.Verify(x =>
                x.AdjustBalanceAsync(_userId, 50, BalanceEnum.Plus),
                Times.Once
            );
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldSoftDeleteExpense_WhenValid()
        {
            SetupCategory("Expense");

            var expense = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                CategoryId = _categoryId,
                Amount = 80,
                TransactionDate = DateTimeOffset.UtcNow
            };

            await Context.Transactions.AddAsync(expense);
            await SaveAndClearAsync();

            var command = new DeleteExpenseCommand(expense.Id);

            var result = await _handler.Handle(command, default);
            result.Should().BeTrue();

            var deleted = await Context.Transactions.FindAsync(expense.Id);
            deleted!.DeletedTime.Should().NotBeNull();
        }
    }
}
