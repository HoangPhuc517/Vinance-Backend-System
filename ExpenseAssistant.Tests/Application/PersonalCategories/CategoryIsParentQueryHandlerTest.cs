namespace ExpenseAssistant.Tests.Application.PersonalCategories
{
    public class CategoryIsParentQueryHandlerTest : BaseTest
    {
        private readonly CategoryIsParentQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUser;
        private readonly Guid _userId = Guid.NewGuid();

        public CategoryIsParentQueryHandlerTest()
        {
            _mockUser = MockingHelper.CreateMock<IUserContextService>();

            _mockUser.SetupReturn(x => x.GetUserId(), _userId);

            _handler = new CategoryIsParentQueryHandler(
                UnitOfWork,
                LoggerFactory.CreateLogger<CategoryIsParentQueryHandler>(),
                _mockUser.Object,
                Mapper
            );
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            _mockUser.SetupReturn(x => x.GetUserId(), (Guid?)null);

            var query = new CategoryIsParentQuery(null, null, null, null);

            Func<Task> act = async () => await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrow_WhenNoCategoriesFound()
        {
            var query = new CategoryIsParentQuery(Guid.NewGuid(), null, "NotExist", null);

            Func<Task> act = async () => await _handler.Handle(query, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnAllRootCategories()
        {
            var defaultCategories = DefaultCategoryFactory.CreateMany(2);
            var personalCategories = PersonalCategoryFactory.CreateMany(_userId, 2);

            await Context.DefaultCategories.AddRangeAsync(defaultCategories);
            await Context.PersonalCategories.AddRangeAsync(personalCategories);
            await SaveAndClearAsync();


            var query = new CategoryIsParentQuery(null, null, null, null);

            var result = await _handler.Handle(query, default);

            result.Should().HaveCount(defaultCategories.Count + personalCategories.Count);
            result.All(c => c.Children != null).Should().BeTrue();
        }

        //--------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnChildren_WhenCategoryIdProvided()
        {
            var parent = DefaultCategoryFactory.CreateIncome("Parent");
            var child1 = DefaultCategoryFactory.CreateWithParent(parent, "Child1");
            var child2 = PersonalCategoryFactory.CreateIncome(_userId, "Child2", parent.Id);

            await Context.DefaultCategories.AddRangeAsync(parent, child1);
            await Context.PersonalCategories.AddAsync(child2);
            await SaveAndClearAsync();

            var query = new CategoryIsParentQuery(parent.Id, null, null, null);

            var result = await _handler.Handle(query, default);

            result.Should().HaveCount(2);
            result.All(c => c.Id == child1.Id || c.Id == child2.Id).Should().BeTrue();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByCategoryType()
        {
            var cate1 = DefaultCategoryFactory.CreateExpense("Cate1");
            var cate2 = PersonalCategoryFactory.CreateIncome(_userId, "Cate2");

            await Context.DefaultCategories.AddAsync(cate1);
            await Context.PersonalCategories.AddAsync(cate2);
            await SaveAndClearAsync();

            var query = new CategoryIsParentQuery(null, GetCateType.Income, null, null);

            var result = await _handler.Handle(query, default);

            result.Should().HaveCount(1);
            result[0].Name.Should().Be("Cate2");
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByCategoryName()
        {
            var cate1 = DefaultCategoryFactory.CreateExpense( "Food");
            var cate2 = PersonalCategoryFactory.CreateIncome(_userId, "Foodie");

            await Context.DefaultCategories.AddAsync(cate1);
            await Context.PersonalCategories.AddAsync(cate2);
            await SaveAndClearAsync();

            var query = new CategoryIsParentQuery(null, null, "food", null);

            var result = await _handler.Handle(query, default);

            result.Should().HaveCount(2);
            result.All(c => c.Name.ToLower().Contains("food")).Should().BeTrue();
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnAllDebtCategories_WhenCategoryTypeIsDebt()
        {
            // Tạo 4 default categories thuộc 4 loại nợ
            var borrow = DefaultCategoryFactory.CreateDefault("Borrow", CategoryType.Borrow.ToString());
            var lend = DefaultCategoryFactory.CreateDefault("Lend", CategoryType.Lend.ToString());
            var repay = DefaultCategoryFactory.CreateDefault("Repay", CategoryType.Repay.ToString());
            var debtCollection = DefaultCategoryFactory.CreateDefault("DebtCollection", CategoryType.DebtCollection.ToString());

            await Context.DefaultCategories.AddRangeAsync(borrow, lend, repay, debtCollection);
            await SaveAndClearAsync();

            var query = new CategoryIsParentQuery(null, GetCateType.Debt, null, null);

            var result = await _handler.Handle(query, default);

            result.Should().HaveCount(4);
            var names = result.Select(c => c.Name).ToList();
            names.Should().Contain(new[] { "Borrow", "Lend", "Repay", "DebtCollection" });
        }

    }
}
