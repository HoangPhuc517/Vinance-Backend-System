namespace ExpenseAssistant.Tests.Application.DefaultCategories
{
    public class UpdateDefaultCategoryCommandHandlerTest : BaseTest
    {
        private readonly UpdateDefaultCategoryCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;


        public UpdateDefaultCategoryCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();

            _mockUser.SetupReturn(x => x.GetUserId(), Guid.NewGuid());

            _handler = new UpdateDefaultCategoryCommandHandler(UnitOfWork, _mockUser.Object);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShowThrow_WhenDuplicateName()
        {
            var categoryFirstDb = DefaultCategoryFactory.CreateIncome("Salary");
            var categorySecondDb = DefaultCategoryFactory.CreateExpense("Food");

            await Context.DefaultCategories.AddRangeAsync(categoryFirstDb, categorySecondDb);
            await SaveAndClearAsync();

            var updateCategory = new UpdateCategoryRequest
            {
                Name = categoryFirstDb.Name,
                Type = CategoryType.Expense,
                Icon = categorySecondDb.Icon,
                ParentId = categorySecondDb.ParentId
            };

            var command = new UpdateDefaultCategoryCommand(categorySecondDb.Id, updateCategory);

            Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

            var ex = await action.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageDuplicateCategoryName);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShowThrow_WhenCategoryNotFound()
        {
            var updateCategory = new UpdateCategoryRequest();

            var command = new UpdateDefaultCategoryCommand(Guid.NewGuid(), updateCategory);

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);

        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShowThrow_WhenCategoryHaveChild()
        {
            var update = DefaultCategoryFactory.CreateIncome("Update");
            var child = DefaultCategoryFactory.CreateWithParent(update, "Child", update.Type);

            await Context.DefaultCategories.AddRangeAsync(update, child);
            await SaveAndClearAsync();

            var updateDto = new UpdateCategoryRequest
            {
                Name = update.Name,
                Type = CategoryType.Income,
                ParentId = Guid.NewGuid(),
            };

            var command = new UpdateDefaultCategoryCommand(update.Id, updateDto);
            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.CannotUpdateDueToExistingChild);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentCategoryNotFound()
        {
            var current = DefaultCategoryFactory.CreateIncome("Salary");
            await Context.DefaultCategories.AddAsync(current);
            await SaveAndClearAsync();

            var updateDto = new UpdateCategoryRequest
            {
                Name = current.Name,
                Type = CategoryType.Income,
                ParentId = Guid.NewGuid()
            };

            var command = new UpdateDefaultCategoryCommand(current.Id, updateDto);

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryNotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentIsChild()
        {
            var root = DefaultCategoryFactory.CreateIncome("Root");

            var child = DefaultCategoryFactory.CreateWithParent(root, "Child", root.Type);

            var updateTarget = DefaultCategoryFactory.CreateIncome("UpdateTarget");

            await Context.DefaultCategories.AddRangeAsync(root, child, updateTarget);
            await SaveAndClearAsync();

            var updateDto = new UpdateCategoryRequest
            {
                Name = updateTarget.Name,
                Type = CategoryType.Income,
                ParentId = child.Id 
            };

            var command = new UpdateDefaultCategoryCommand(updateTarget.Id, updateDto);

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryIsChild);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenTryingToSetParentAsSelf()
        {
            var cate = DefaultCategoryFactory.CreateExpense("Travel");

            await Context.DefaultCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var updateDto = new UpdateCategoryRequest
            {
                Name = "Updated",
                Type = CategoryType.Expense,
                ParentId = cate.Id
            };

            var command = new UpdateDefaultCategoryCommand(cate.Id, updateDto);

            Func<Task> action = async () => await _handler.Handle(command, default);

            var ex = await action.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentIsItselt);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateSuccessfully()
        {
            var cate = DefaultCategoryFactory.CreateExpense("Food");
            await Context.DefaultCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var updateDto = new UpdateCategoryRequest
            {
                Name = "Updated Food",
                Type = CategoryType.Expense,
                Icon = "updated-icon",
                ParentId = null
            };

            var command = new UpdateDefaultCategoryCommand(cate.Id, updateDto);

            var result = await _handler.Handle(command, default);

            result.Should().BeTrue();

            var updated = await Context.DefaultCategories.FirstAsync(c => c.Id == cate.Id);

            updated.Name.Should().Be(updateDto.Name);
            updated.Type.Should().Be(updateDto.Type.ToString());
            updated.Icon.Should().Be(updateDto.Icon);
            updated.ParentId.Should().BeNull();
        }
    }
}
