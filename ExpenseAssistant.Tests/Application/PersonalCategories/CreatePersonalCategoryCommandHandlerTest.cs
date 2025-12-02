using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Tests.Application.PersonalCategories
{
    public class CreatePersonalCategoryCommandHandlerTest : BaseTest
    {
        private readonly CreatePersonalCategoryCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Mock<IFeaturePermissionUtil> _mockFeaturePermissionUtil;

        private readonly Guid _userId = Guid.NewGuid();

        public CreatePersonalCategoryCommandHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();
            _mockFeaturePermissionUtil = MockingHelper.CreateMock<IFeaturePermissionUtil>();

            _mockUser.SetupReturn(x => x.GetUserId(), _userId);

            // Setup default mock behavior for feature permission
            _mockFeaturePermissionUtil
                .Setup(x => x.CanUseFeatureAsync(_userId, It.IsAny<FeatureType>()))
                .ReturnsAsync((true, (string?)null));
            _mockFeaturePermissionUtil
                .Setup(x => x.IncrementFeatureUsageAsync(_userId, It.IsAny<FeatureType>()))
                .Returns(Task.CompletedTask);

            var categoryUtil = new CategoryUtil(UnitOfWork);

            _handler = new CreatePersonalCategoryCommandHandler(
                UnitOfWork,
                Mapper,
                categoryUtil,
                _mockUser.Object,
                _mockFeaturePermissionUtil.Object
            );
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.SetupReturn(x => x.GetUserId(), (Guid?)null);

            var req = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "Test",
                Type = FlowCate.Income
            });

            Func<Task> act = async () => await _handler.Handle(req, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenDuplicateName()
        {
            var defaultCategories = DefaultCategoryFactory.CreateMany(5);
            var personalCategories = PersonalCategoryFactory.CreateMany(_userId, 5);

            var update = PersonalCategoryFactory.CreateIncome(_userId, "Update");
            personalCategories.Add(update);

            await Context.DefaultCategories.AddRangeAsync(defaultCategories);
            await Context.PersonalCategories.AddRangeAsync(personalCategories);

            await SaveAndClearAsync();

            var updateDto = new CreatePersonalCategoryRequest
            {
                Name = update.Name,
                Type = FlowCate.Income
            };

            var command = new CreatePersonalCategoryCommand(updateDto);

            Func<Task> act = async () => await _handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageDuplicateCategoryName);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreate_WhenNoParent()
        {
            var req = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "Food",
                Icon = "icon-food",
                Type = FlowCate.Expense,
                ParentId = null
            });

            var id = await _handler.Handle(req, default);
            id.Should().NotBe(Guid.Empty);

            var created = await Context.PersonalCategories.FindAsync(id);
            created.Should().NotBeNull();
            created!.UserId.Should().Be(_userId);
            created.Name.Should().Be("Food");
            created.ParentId.Should().BeNull();
            created.DefaultParentId.Should().BeNull();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentNotFound()
        {
            var req = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "Food",
                ParentId = Guid.NewGuid()
            });

            Func<Task> act = async () => await _handler.Handle(req, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryNotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentIsChild()
        {
            var defaultCategories = DefaultCategoryFactory.CreateMany(5);
            var personalCategories = PersonalCategoryFactory.CreateMany(_userId, 5);

            var parent = PersonalCategoryFactory.CreateIncome(_userId, "Parent", defaultCategories[0].Id);
            personalCategories.Add(parent);

            await Context.DefaultCategories.AddRangeAsync(defaultCategories);
            await Context.PersonalCategories.AddRangeAsync(personalCategories);

            await SaveAndClearAsync();

            var req = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "Food",
                ParentId = parent.Id
            });

            Func<Task> act = async () => await _handler.Handle(req, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryIsChild);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreate_WhenParentIsValid()
        {
            var parent = PersonalCategoryFactory.CreateIncome(_userId, "Parent");
            
            await Context.PersonalCategories.AddAsync(parent);
            await SaveAndClearAsync();

            var commamd = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "Child",
                ParentId = parent.Id
            });

            var id = await _handler.Handle(commamd, default);

            id.Should().NotBeEmpty();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenParentBelongsToAnotherUser()
        {
            var personalCategories = PersonalCategoryFactory.CreateMany(Guid.NewGuid(), 5);

            await Context.PersonalCategories.AddRangeAsync(personalCategories);
            await SaveAndClearAsync();

            var commamd = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "Test",
                ParentId = _userId,
            });

            Func<Task> act = async () => await _handler.Handle(commamd, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ParentCategoryNotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnValidGuid()
        {
            var commamd = new CreatePersonalCategoryCommand(new CreatePersonalCategoryRequest
            {
                Name = "ReturnTest"
            });

            var id = await _handler.Handle(commamd, default);

            id.Should().NotBe(Guid.Empty);
        }
    }
}
