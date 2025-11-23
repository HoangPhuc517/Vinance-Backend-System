namespace ExpenseAssistant.Tests.Application.DefaultCategories
{
    public class DeleteDefaultCategoryCommandHandlerTest : BaseTest
    {
        private readonly DeleteDefaultCategoryCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;

        public DeleteDefaultCategoryCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();
            _mockUser.SetupReturn(x => x.GetUserId(), Guid.NewGuid());

            _handler = new DeleteDefaultCategoryCommandHandler(UnitOfWork, _mockUser.Object);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryNotFound()
        {
            var command = new DeleteDefaultCategoryCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryHasTransactions()
        {
            var cate = DefaultCategoryFactory.CreateExpense("Food");
            await Context.DefaultCategories.AddAsync(cate);

            var trx = TransactionFactory.CreateDefault(_mockUser.Object.GetUserId()!.Value, cate.Id);

            await Context.Transactions.AddAsync(trx);
            await SaveAndClearAsync();

            var command = new DeleteDefaultCategoryCommand(cate.Id);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.CategoryHaveTransaction);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteSuccessfully()
        {
            var cate = DefaultCategoryFactory.CreateExpense("Bills");

            await Context.DefaultCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var command = new DeleteDefaultCategoryCommand(cate.Id);

            var result = await _handler.Handle(command, default);

            result.Should().BeTrue();

            var deleted = await Context.DefaultCategories.FirstAsync(x => x.Id == cate.Id);
            deleted.IsDeleted.Should().BeTrue();
            deleted.DeletedTime.Should().NotBeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDeletingAlreadyDeletedCategory()
        {
            var cate = DefaultCategoryFactory.CreateExpense("Transport");

            await Context.DefaultCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var command = new DeleteDefaultCategoryCommand(cate.Id);
            await _handler.Handle(command, default);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }
    }
}
