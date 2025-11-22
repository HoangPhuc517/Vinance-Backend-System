namespace ExpenseAssistant.Tests.Application.PersonalCategories
{
    public class DeletePersonalCategoryCommandHandlerTest : BaseTest
    {
        private readonly DeletePersonalCategoryCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Guid _userId = Guid.NewGuid();

        public DeletePersonalCategoryCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();
            _mockUser.SetupReturn(x => x.GetUserId(), _userId);

            _handler = new DeletePersonalCategoryCommandHandler(UnitOfWork, _mockUser.Object);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.SetupReturn(x => x.GetUserId(), (Guid?)null);

            var command = new DeletePersonalCategoryCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryNotFound()
        {
            var command = new DeletePersonalCategoryCommand(Guid.NewGuid());

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryHasTransaction()
        {
            var category = PersonalCategoryFactory.CreateIncome(_userId, "Cate");
            var transaction = TransactionFactory.CreateDefault(_userId, category.Id);

            await Context.PersonalCategories.AddAsync(category);
            await Context.Transactions.AddAsync(transaction);
            await SaveAndClearAsync();

            var command = new DeletePersonalCategoryCommand(category.Id);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.CategoryHaveTransaction);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldDeleteSuccessfully()
        {
            var category = PersonalCategoryFactory.CreateIncome(_userId, "Cate");

            await Context.PersonalCategories.AddAsync(category);
            await SaveAndClearAsync();

            var command = new DeletePersonalCategoryCommand(category.Id);

            var result = await _handler.Handle(command, default);

            result.Should().BeTrue();

            var deleted = await Context.PersonalCategories
                                       .FirstOrDefaultAsync(x => x.Id == category.Id);

            deleted.Should().BeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDeleteOtherUserCategory()
        {
            var category = PersonalCategoryFactory.CreateIncome(Guid.NewGuid(), "OtherUserCate");

            await Context.PersonalCategories.AddAsync(category);
            await SaveAndClearAsync();

            var command = new DeletePersonalCategoryCommand(category.Id);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }
    }
}
