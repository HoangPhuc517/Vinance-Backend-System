namespace ExpenseAssistant.Tests.Application.DefaultCategories
{
    public class CreateDefaultCategoryCommandHandlerTest : BaseTest
    {
        private readonly CreateDefaultCategoryCommandHandler _handler;
        public CreateDefaultCategoryCommandHandlerTest()
        {
            _handler = new CreateDefaultCategoryCommandHandler(UnitOfWork, Mapper);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreateCategorySuccessfully()
        {
            var request = new CreateDefaultCategoryRequest
            {
                Name = "Food",
                Type = CategoryType.Expense,
                Icon = "icon-food",
                ParentId = null
            };

            var command = new CreateDefaultCategoryCommand(request);

            var id = await _handler.Handle(command, CancellationToken.None);

            var categotyDefault = await Context.DefaultCategories
                                               .FirstOrDefaultAsync(c => c.Id == id);

            id.Should().NotBe(Guid.Empty);
            categotyDefault.Should().NotBeNull();
            categotyDefault!.Name.Should().Be(request.Name);
            categotyDefault!.Type.Should().Be(request.Type.ToString());
            categotyDefault!.Icon.Should().NotBeNullOrEmpty();
            categotyDefault!.ParentId.Should().BeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateName()
        {
            var existing = DefaultCategoryFactory.CreateDefault("Food");
            await Context.DefaultCategories.AddAsync(existing);
            await SaveAndClearAsync();

            var request = new CreateDefaultCategoryRequest
            {
                Name = "Food",
                Type = CategoryType.Expense
            };

            var command = new CreateDefaultCategoryCommand(request);

            Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

            var ex = await action.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageDuplicateCategoryName);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentCategoryNotFound()
        {
            var request = new CreateDefaultCategoryRequest
            {
                Name = "Food",
                Type = CategoryType.Expense,
                ParentId = Guid.NewGuid()
            };

            var command = new CreateDefaultCategoryCommand(request);

            Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

            var ex = await action.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryNotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentCategoryIsChild()
        {
            var root = DefaultCategoryFactory.CreateDefault("Root");
            var child = DefaultCategoryFactory.CreateDefault("Child");
            child.ParentId = root.Id;

            await Context.DefaultCategories.AddRangeAsync(root, child);
            await SaveAndClearAsync();

            var request = new CreateDefaultCategoryRequest
            {
                Name = "New Category",
                Type = CategoryType.Expense,
                ParentId = child.Id
            };

            var command = new CreateDefaultCategoryCommand(request);

            Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

            var ex = await action.Should().ThrowAsync<BaseException>();

            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryIsChild);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreate_WhenParentCategoryIsValid()
        {
            var parent = DefaultCategoryFactory.CreateDefault("Parent");

            await Context.DefaultCategories.AddAsync(parent);
            await SaveAndClearAsync();

            var request = new CreateDefaultCategoryRequest
            {
                Name = "Child Category",
                Type = CategoryType.Expense,
                ParentId = parent.Id
            };

            var command = new CreateDefaultCategoryCommand(request);

            var createdId = await _handler.Handle(command, CancellationToken.None);

            var created = await Context.DefaultCategories.FirstAsync(c => c.Id == createdId);

            createdId.Should().NotBeEmpty();
            created.ParentId.Should().Be(parent.Id);
        }
    }
}
