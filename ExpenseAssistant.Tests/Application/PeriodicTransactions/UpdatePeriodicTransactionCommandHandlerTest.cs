namespace ExpenseAssistant.Tests.Application.PeriodicTransactions
{
    public class UpdatePeriodicTransactionCommandHandlerTest : BaseTest
    {
        private readonly Mock<IUserContextService> _mockUserContext;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly ILogger<UpdatePeriodicTransactionCommandHandler> _logger;
        private readonly Mock<IPeriodicTransationUtil> _mockPeriodicTransactionUtil;

        private readonly UpdatePeriodicTransactionCommandHandler _handler;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _cateId = Guid.NewGuid();
        private readonly Guid _cateId2 = Guid.NewGuid();

        public UpdatePeriodicTransactionCommandHandlerTest()
        {
            _mockUserContext = new Mock<IUserContextService>();
            _mockCategoryUtil = new Mock<ICategoryUtil>();
            _logger = CreateLogger<UpdatePeriodicTransactionCommandHandler>();
            _mockPeriodicTransactionUtil = new Mock<IPeriodicTransationUtil>();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(_userId);

            _handler = new UpdatePeriodicTransactionCommandHandler(
                UnitOfWork,
                Mapper,
                _mockCategoryUtil.Object,
                _mockUserContext.Object,
                _logger,
                _mockPeriodicTransactionUtil.Object
            );
        }

        private UpdatePeriodicTransactionCommand CreateValidCommand(Guid id)
        {
            return new UpdatePeriodicTransactionCommand(
                id,
                new UpdatePeriodicRequest
                {
                    Note = "Updated Note",
                    Amount = 200000,
                    TransactionDate = DateTime.UtcNow.AddDays(3).ToString("dd/MM/yyyy"),
                    EndDate = DateTime.UtcNow.AddDays(10).ToString("dd/MM/yyyy"),
                    NumberOfPeriods = 1,
                    TypeOfPeriod = TypeOfPeriodEnum.Monthly,
                    CategoryId = _cateId,
                    IsActive = true
                }
            );
        }

        private PeriodicTransaction InsertSampleEntity()
        {
            var entity = new PeriodicTransaction
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                CategoryId = _cateId,
                Note = "Old Note",
                Amount = 100000,
                TransactionDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(5),
                NumberOfPeriods = 1,
                TypeOfPeriod = "Monthly",
                IsActive = true
            };

            Context.PeriodicTransactions.Add(entity);
            Context.SaveChanges();
            Context.ChangeTracker.Clear();

            return entity;
        }

        // ---------------------------------------------------------
        // CASE 1 — SUCCESS
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateSuccessfully()
        {
            await ClearDatabaseAsync();
            var entity = InsertSampleEntity();

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>
                             {
                                 new CategoryLookupResponse { Id = _cateId, Type = "Expense", Name = "Test" }
                             });

            var command = CreateValidCommand(entity.Id);

            await _handler.Handle(command, default);

            var updated = await Context.PeriodicTransactions.FirstAsync();

            updated.Note.Should().Be("Updated Note");
            updated.Amount.Should().Be(200000);
        }

        // ---------------------------------------------------------
        // CASE 2 — NOT FOUND
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenNotFound()
        {
            var cmd = CreateValidCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(404);
        }

        // ---------------------------------------------------------
        // CASE 3 — INVALID DATE
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenInvalidDate()
        {
            var entity = InsertSampleEntity();

            var cmd = CreateValidCommand(entity.Id);
            cmd.UpdatePeriodicRequest.TransactionDate = DateTime.UtcNow.AddDays(10).ToString("dd/MM/yyyy");
            cmd.UpdatePeriodicRequest.EndDate = DateTime.UtcNow.AddDays(1).ToString("dd/MM/yyyy");

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidPeriodicTransactionDate);
        }

        // ---------------------------------------------------------
        // CASE 4 — BOTH END DATE + REPETITIONS
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenBothEndDateAndRepetitions()
        {
            var entity = InsertSampleEntity();

            var cmd = CreateValidCommand(entity.Id);
            cmd.UpdatePeriodicRequest.NumberOfRepetitions = 3;

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageOnlyEndDateOrNumberOfRepetitions);
        }

        // ---------------------------------------------------------
        // CASE 5 — USER NULL
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserNull()
        {
            _mockUserContext.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var entity = InsertSampleEntity();
            var cmd = CreateValidCommand(entity.Id);

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }

        // ---------------------------------------------------------
        // CASE 6 — DUPLICATE
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateExists()
        {
            await ClearDatabaseAsync();

            var entity = InsertSampleEntity();
            var dup = InsertSampleEntity();

            // Duplicate exact fields except Id
            dup.Note = "Updated Note";
            dup.Amount = 200000;
            dup.TransactionDate = DateTimeHelper.ParseToUtc("01/01/2030")!.Value;
            dup.EndDate = DateTimeHelper.ParseToUtc("05/01/2030");
            dup.NumberOfPeriods = 1;
            dup.TypeOfPeriod = "Monthly";
            dup.CategoryId = _cateId;

            Context.Update(dup);
            await SaveAndClearAsync();

            var cmd = new UpdatePeriodicTransactionCommand(
                entity.Id,
                new UpdatePeriodicRequest
                {
                    Note = dup.Note,
                    Amount = dup.Amount,
                    TransactionDate = "01/01/2030",
                    EndDate = "05/01/2030",
                    NumberOfPeriods = 1,
                    TypeOfPeriod = TypeOfPeriodEnum.Monthly,
                    CategoryId = _cateId,
                    IsActive = true
                }
            );

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(409);
        }

        // ---------------------------------------------------------
        // CASE 7 — INVALID CATEGORY
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenInvalidCategory()
        {
            var entity = InsertSampleEntity();

            var cmd = CreateValidCommand(entity.Id);
            cmd.UpdatePeriodicRequest.CategoryId = Guid.NewGuid();

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>());

            Func<Task> act = async () => await _handler.Handle(cmd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidCategory);
        }

        // ---------------------------------------------------------
        // CASE 8 — CATEGORY NOT CHANGED (NO NEED TO CALL CATEGORY UTIL)
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldNotCallCategoryUtil_WhenCategoryNotChanged()
        {
            var entity = InsertSampleEntity();

            var cmd = CreateValidCommand(entity.Id);

            await _handler.Handle(cmd, default);

            _mockCategoryUtil.Verify(
                x => x.GetCategoriesByUserIdAsync(It.IsAny<Guid>()),
                Times.Never);
        }

        // ---------------------------------------------------------
        // CASE 9 — UPDATE BUT KEEP SAME VALUES
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdate_WhenValuesSame()
        {
            var entity = InsertSampleEntity();

            var cmd = new UpdatePeriodicTransactionCommand(
                entity.Id,
                new UpdatePeriodicRequest
                {
                    Note = entity.Note,
                    Amount = entity.Amount,
                    TransactionDate = entity.TransactionDate.ToString("dd/MM/yyyy"),
                    EndDate = entity.EndDate?.ToString("dd/MM/yyyy"),
                    TypeOfPeriod = TypeOfPeriodEnum.Monthly,
                    NumberOfPeriods = entity.NumberOfPeriods,
                    CategoryId = entity.CategoryId,
                    IsActive = entity.IsActive
                }
            );

            await _handler.Handle(cmd, default);

            var updated = await Context.PeriodicTransactions.FirstAsync();

            updated.Note.Should().Be(entity.Note);
        }

        // ---------------------------------------------------------
        // CASE 10 — CATEGORY CHANGED AND VALID
        // ---------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdate_WhenCategoryChangedAndValid()
        {
            var entity = InsertSampleEntity();

            _mockCategoryUtil.Setup(x => x.GetCategoriesByUserIdAsync(_userId))
                             .ReturnsAsync(new List<CategoryLookupResponse>
                             {
                                 new CategoryLookupResponse { Id = _cateId2, Type = "Expense", Name = "Another" }
                             });

            var cmd = CreateValidCommand(entity.Id);
            cmd.UpdatePeriodicRequest.CategoryId = _cateId2;

            await _handler.Handle(cmd, default);

            var updated = await Context.PeriodicTransactions.FirstAsync();

            updated.CategoryId.Should().Be(_cateId2);
        }
    }
}
