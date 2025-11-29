namespace ExpenseAssistant.Tests.Application.PeriodicTransactions
{
    public class DeletePeriodicTransactionCommandHandlerTest : BaseTest
    {
        private readonly DeletePeriodicTransactionCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContext;
        private readonly Mock<ILogger<DeletePeriodicTransactionCommandHandler>> _mockLogger;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _id = Guid.NewGuid();

        public DeletePeriodicTransactionCommandHandlerTest()
        {
            _mockUserContext = new Mock<IUserContextService>();
            _mockLogger = new Mock<ILogger<DeletePeriodicTransactionCommandHandler>>();
            _mockCategoryUtil = new Mock<ICategoryUtil>();

            _handler = new DeletePeriodicTransactionCommandHandler(
                UnitOfWork,             
                _mockUserContext.Object,
                _mockLogger.Object,
                Mapper,
                _mockCategoryUtil.Object
            );
        }

        private PeriodicTransaction CreateEntity()
        {
            return new PeriodicTransaction
            {
                Id = _id,
                UserId = _userId,
                CategoryId = Guid.NewGuid(),
                Amount = 100,
                Note = "Test",
                TypeOfPeriod = "Daily",
                CreatedTime = DateTime.UtcNow
            };
        }

        // ============================================================================
        // CASE 1 — SUCCESS
        // ============================================================================
        [Fact]
        public async Task Handle_ShouldDeleteSuccessfully()
        {
            await ClearDatabaseAsync();

            var entity = CreateEntity();
            await Context.PeriodicTransactions.AddAsync(entity);
            await Context.SaveChangesAsync();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(_userId);

            var command = new DeletePeriodicTransactionCommand(_id);

            await _handler.Handle(command, default);

            var deleted = await Context.PeriodicTransactions
                                      .IgnoreQueryFilters()
                                      .FirstOrDefaultAsync(x => x.Id == _id);

            deleted.Should().BeNull("because DeleteAsync currently performs a hard delete.");
        }

        // ============================================================================
        // CASE 2 — NOT FOUND → 404
        // ============================================================================
        [Fact]
        public async Task Handle_ShouldThrowNotFound_WhenPeriodicTransactionDoesNotExist()
        {
            await ClearDatabaseAsync();

            _mockUserContext.Setup(x => x.GetUserId()).Returns(_userId);

            var command = new DeletePeriodicTransactionCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(command, default);

            await act.Should().ThrowAsync<BaseException>()
                     .Where(ex => ex.ErrorCode == StatusCodes.Status404NotFound);
        }

        // ============================================================================
        // CASE 3 — USER NOT AUTHENTICATED → 401
        // ============================================================================
        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenUserIdIsNull()
        {
            await ClearDatabaseAsync();

            _mockUserContext.Setup(x => x.GetUserId()).Returns((Guid?)null);

            var command = new DeletePeriodicTransactionCommand(_id);

            Func<Task> act = async () => await _handler.Handle(command, default);

            await act.Should().ThrowAsync<BaseException>()
                     .Where(ex => ex.ErrorCode == StatusCodes.Status401Unauthorized);
        }
    }

}
