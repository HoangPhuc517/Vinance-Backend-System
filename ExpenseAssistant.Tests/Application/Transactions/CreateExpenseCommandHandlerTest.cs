namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class CreateExpenseCommandHandlerTest : BaseTest
    {
        private readonly CreateExpenseCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly Mock<IBalanceUtil> _mockBalanceUtil;
        private readonly Mock<IEventPublisher> _mockEventPublisher;
        private readonly ILogger<CreateExpenseCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _categoryId = Guid.NewGuid();

        public CreateExpenseCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();
            _mockCategoryUtil = MockingHelper.CreateMock<ICategoryUtil>();
            _mockBalanceUtil = MockingHelper.CreateMock<IBalanceUtil>();
            _mockEventPublisher = MockingHelper.CreateMock<IEventPublisher>();

            _mockUser.SetupReturn(x => x.GetUserId(), _userId);
            _logger = LoggerFactory.CreateLogger<CreateExpenseCommandHandler>();

            _handler = new CreateExpenseCommandHandler(
                _logger,
                _mockUser.Object,
                Mapper,
                UnitOfWork,
                _mockCategoryUtil.Object,
                _mockBalanceUtil.Object,
                _mockEventPublisher.Object);
        }

        // -------------------------
        // Helpers to reduce repetition
        // -------------------------
        private void SetupValidCategory(string type = "Expense")
        {
            var cate = new CategoryLookupResponse
            {
                Id = _categoryId,
                Name = "Test",
                Type = type
            };

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse> { cate });
        }

        private void SetupEmptyCategory()
        {
            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>());
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.SetupReturn(x => x.GetUserId(), null);

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = "12/12/2024",
                CategoryId = _categoryId
            });

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenBothEventAndSavingProvided()
        {
            SetupValidCategory();

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 50,
                TransactionDate = "12/11/2024",
                CategoryId = _categoryId,
                EventId = Guid.NewGuid(),
                SavingGoalId = Guid.NewGuid()
            });

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageOnlyEventOrSaving);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryInvalid()
        {
            SetupEmptyCategory();

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = "12/11/2024",
                CategoryId = Guid.NewGuid()
            });

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidCategory);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenEventNotFound()
        {
            SetupValidCategory();

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = "11/12/2024",
                CategoryId = _categoryId,
                EventId = Guid.NewGuid()
            });

            Func<Task> action = async () => await _handler.Handle(command, default);

            (await action.Should().ThrowAsync<BaseException>())
                .Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageEventInValid);
        }

        //--------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenEventDateOutOfRange()
        {
            SetupValidCategory();

            // add one transaction today
            var day = DateTime.UtcNow.Day;
            var now = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, day, 0, 0, 0, TimeSpan.FromHours(0));

            var ev = new Event
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                Amount = 1000000,
                Status = EventStatus.Active.ToString(),
                StartDate = now.AddDays(10),
                EndDate = now.AddDays(12)
            };

            await Context.Events.AddAsync(ev);
            await SaveAndClearAsync();



            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = now.ToString("dd/MM/yyyy"),
                CategoryId = _categoryId,
                EventId = ev.Id
            });

            Func<Task> action = async () => await _handler.Handle(command, default);

            (await action.Should().ThrowAsync<BaseException>())
                .Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageEventInValid);
        }

        //--------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenSavingGoalNotFound()
        {
            SetupValidCategory();

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = "12/11/2025",
                CategoryId = _categoryId,
                SavingGoalId = Guid.NewGuid()
            });

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageSavingInValid);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryIsNotSavingType()
        {
            SetupValidCategory(type: CategoryType.Expense.ToString());

            var savingGoalId = Guid.NewGuid();

            var saving = new SavingGoal
            {
                Id = savingGoalId,
                UserId = _userId,
                Status = SavingGoalStatus.Active.ToString(),
                AmountAvailable = 0
            };

            await Context.SavingGoals.AddAsync(saving);
            await SaveAndClearAsync();

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                CategoryId = _categoryId,
                SavingGoalId = savingGoalId
            });

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageCategoryNotSavingType);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldIncreaseSavingGoalAmount_WhenValid()
        {
            SetupValidCategory(type: CategoryType.TransferSaving.ToString());

            var savingGoalId = Guid.NewGuid();

            var saving = new SavingGoal
            {
                Id = savingGoalId,
                UserId = _userId,
                Status = SavingGoalStatus.Active.ToString(),
                AmountAvailable = 0
            };

            await Context.SavingGoals.AddAsync(saving);
            await SaveAndClearAsync();

            _mockBalanceUtil.Setup(x => x.AdjustBalanceAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                            .Returns(Task.CompletedTask);

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 200,
                TransactionDate = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                CategoryId = _categoryId,
                SavingGoalId = savingGoalId
            });

            var id = await _handler.Handle(command, default);
            id.Should().NotBe(Guid.Empty);

            var updated = await Context.SavingGoals.FindAsync(savingGoalId);
            updated!.AmountAvailable.Should().Be(200);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreateTransaction_AndInsertInvoice_WhenFileProvided()
        {
            var cate = new CategoryLookupResponse
            {
                Id = _categoryId,
                Name = "Test",
                Type = CategoryType.Expense.ToString()
            };

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                .ReturnsAsync(new List<CategoryLookupResponse> { cate });

            _mockBalanceUtil.Setup(x => x.AdjustBalanceAsync(_userId, It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                .Returns(Task.CompletedTask);

            var content = "dummy file content";
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            var ms = new MemoryStream(bytes);
            IFormFile formFile = new FormFile(ms, 0, bytes.Length, "Invoice", "invoice.png")
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };

            var transactionDto = new CreateExpenseRequest
            {
                Amount = 150,
                TransactionDate = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                CategoryId = _categoryId,
                Invoice = formFile
            };

            var command = new CreateExpenseCommand(transactionDto);

            var id = await _handler.Handle(command, default);

            id.Should().NotBe(Guid.Empty);

            var tran = await Context.Transactions.FindAsync(id);

            tran.Should().NotBeNull();

            var invoice = await Context.Invoices.FirstOrDefaultAsync(i => i.TransactionId == id);
            invoice.Should().NotBeNull();
            invoice!.Type.Should().Be("image/png");
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreateTransaction_WhenNoFile_AndNoEventOrSaving()
        {
            SetupValidCategory();

            _mockBalanceUtil.Setup(x => x.AdjustBalanceAsync(_userId, It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                            .Returns(Task.CompletedTask);

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 80,
                TransactionDate = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                CategoryId = _categoryId
            });

            var id = await _handler.Handle(command, default);

            var tran = await Context.Transactions.FindAsync(id);
            tran.Should().NotBeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenTransactionDateIsInFuture()
        {
            SetupValidCategory();

            var futureDate = DateTime.UtcNow.AddDays(1).ToString("dd/MM/yyyy");

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 100,
                TransactionDate = futureDate,
                CategoryId = _categoryId
            });

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageDateTime);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreateTransaction_WhenValidEventAndDateInRange()
        {
            SetupValidCategory(type: CategoryType.Expense.ToString());

            var ev = new Event
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                Amount = 999,
                Status = EventStatus.Active.ToString(),
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(5)
            };

            await Context.Events.AddAsync(ev);
            await SaveAndClearAsync();

            _mockBalanceUtil.Setup(x => x.AdjustBalanceAsync(_userId, It.IsAny<decimal>(), It.IsAny<BalanceEnum>()))
                            .Returns(Task.CompletedTask);

            var command = new CreateExpenseCommand(new CreateExpenseRequest
            {
                Amount = 120,
                TransactionDate = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                CategoryId = _categoryId,
                EventId = ev.Id
            });

            var id = await _handler.Handle(command, default);

            id.Should().NotBe(Guid.Empty);

            var tran = await Context.Transactions.FindAsync(id);
            tran.Should().NotBeNull();
            tran!.EventId.Should().Be(ev.Id);
        }
    }
}