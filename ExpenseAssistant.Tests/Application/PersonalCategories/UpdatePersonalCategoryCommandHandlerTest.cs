namespace ExpenseAssistant.Tests.Application.PersonalCategories
{
    public class UpdatePersonalCategoryCommandHandlerTest : BaseTest
    {
        private readonly UpdatePersonalCategoryCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;

        private readonly Guid _userId = Guid.NewGuid();

        public UpdatePersonalCategoryCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();

            _mockUser.SetupReturn(x => x.GetUserId(), _userId);

            var categoryUtil = new CategoryUtil(UnitOfWork);
            
            _handler = new UpdatePersonalCategoryCommandHandler(UnitOfWork, categoryUtil, _mockUser.Object);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.SetupReturn(x => x.GetUserId(), (Guid?)null);

            var command = new UpdatePersonalCategoryCommand(Guid.NewGuid(), new UpdateCategoryRequest());

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenCategoryNotFound()
        {
            var command = new UpdatePersonalCategoryCommand(Guid.NewGuid(), new UpdateCategoryRequest());

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateName()
        {
            var cate1 = PersonalCategoryFactory.CreateIncome(_userId, "A");
            var cate2 = PersonalCategoryFactory.CreateIncome(_userId, "B");

            await Context.PersonalCategories.AddRangeAsync(cate1, cate2);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "A"
            };

            var command = new UpdatePersonalCategoryCommand(cate2.Id, updater);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageDuplicateCategoryName);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenHasChildren_AndParentChanged()
        {
            var parent = PersonalCategoryFactory.CreateIncome(_userId, "Parent");
            var child = PersonalCategoryFactory.CreateIncome(_userId, "Child", null, parent.Id);
            var newParent = PersonalCategoryFactory.CreateIncome(_userId, "NewParent");

            await Context.PersonalCategories.AddRangeAsync(parent, child, newParent);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "Parent",
                ParentId = newParent.Id
            };

            var command = new UpdatePersonalCategoryCommand(parent.Id, updater);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.CannotUpdateDueToExistingChild);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentNotFound()
        {
            var cate = PersonalCategoryFactory.CreateIncome(_userId, "Cate");

            await Context.PersonalCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "NewName",
                ParentId = Guid.NewGuid()
            };

            var command = new UpdatePersonalCategoryCommand(cate.Id, updater);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryNotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentIsChild()
        {
            var parent = PersonalCategoryFactory.CreateIncome(_userId, "Parent");
            var child = PersonalCategoryFactory.CreateIncome(_userId, "Child", parent.Id);

            await Context.PersonalCategories.AddRangeAsync(parent, child);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "NewName",
                ParentId = child.Id
            };

            var command = new UpdatePersonalCategoryCommand(parent.Id, updater);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryIsChild);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdate_WhenParentIsValidPersonal()
        {
            var parent = PersonalCategoryFactory.CreateIncome(_userId, "Parent");
            var cate = PersonalCategoryFactory.CreateIncome(_userId, "Cate");

            await Context.PersonalCategories.AddRangeAsync(parent, cate);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "Updated",
                ParentId = parent.Id
            };

            var command = new UpdatePersonalCategoryCommand(cate.Id, updater);

            var ok = await _handler.Handle(command, default);
            ok.Should().BeTrue();

            var updated = await Context.PersonalCategories.FindAsync(cate.Id);
            updated!.ParentId.Should().Be(parent.Id);
            updated.DefaultParentId.Should().BeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdate_WhenParentIsValidDefault()
        {
            var defaultParents = DefaultCategoryFactory.CreateMany(1);
            var cate = PersonalCategoryFactory.CreateIncome(_userId, "Cate");

            await Context.DefaultCategories.AddRangeAsync(defaultParents);
            await Context.PersonalCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "Updated",
                ParentId = defaultParents[0].Id
            };

            var command = new UpdatePersonalCategoryCommand(cate.Id, updater);

            var ok = await _handler.Handle(command, default);
            ok.Should().BeTrue();

            var updated = await Context.PersonalCategories.FindAsync(cate.Id);
            updated!.DefaultParentId.Should().Be(defaultParents[0].Id);
            updated.ParentId.Should().BeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateBasicFields()
        {
            var cate = PersonalCategoryFactory.CreateIncome(_userId, "Cate");

            await Context.PersonalCategories.AddAsync(cate);
            await SaveAndClearAsync();

            var updater = new UpdateCategoryRequest
            {
                Name = "NewName",
                Icon = "new-icon",
                Type = CategoryType.Expense
            };

            var command = new UpdatePersonalCategoryCommand(cate.Id, updater);

            var ok = await _handler.Handle(command, default);
            ok.Should().BeTrue();

            var updated = await Context.PersonalCategories.FindAsync(cate.Id);
            updated!.Name.Should().Be(updater.Name);
            updated.Icon.Should().Be(updater.Icon);
            updated.Type.Should().Be(updater.Type.ToString());
        }
    }
}
