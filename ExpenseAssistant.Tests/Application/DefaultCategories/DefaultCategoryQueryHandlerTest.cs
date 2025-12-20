namespace ExpenseAssistant.Tests.Application.DefaultCategories
{
    public class DefaultCategoryQueryHandlerTest : BaseTest
    {
        private readonly DefaultCategoryQueryHandler _handler;

        public DefaultCategoryQueryHandlerTest()
        {
            _handler = new DefaultCategoryQueryHandler(UnitOfWork, Mapper);
        }

        private DefaultCategoryQuery BuildQuery(
            string? keyword = null,
            CategoryType? type = null,
            int pageIndex = 1,
            int pageSize = 10,
            bool orderByName = false)
        {
            return new DefaultCategoryQuery(new GetDefaultCategoryListRequest
            {
                Keyword = keyword,
                CategoryType = type,
                PageIndex = pageIndex,
                PageSize = pageSize,
                OrderByName = orderByName
            });
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnAllCategories()
        {
            var items = DefaultCategoryFactory.CreateMany(5);
            await Context.DefaultCategories.AddRangeAsync(items);
            await SaveAndClearAsync();

            var query = BuildQuery();
            var result = await _handler.Handle(query, default);

            result.Items.Should().HaveCount(5);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByKeyword()
        {
            var items = new List<DefaultCategory>
            {
                DefaultCategoryFactory.CreateExpense("Food"),
                DefaultCategoryFactory.CreateExpense("Transport")
            };

            await Context.DefaultCategories.AddRangeAsync(items);
            await SaveAndClearAsync();

            var query = BuildQuery(keyword: "Food");
            var result = await _handler.Handle(query, default);

            result.Items.Should().HaveCount(1);
            result.Items.First().Name.Should().Be("Food");
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByCategoryType()
        {
            var items = new List<DefaultCategory>
            {
                DefaultCategoryFactory.CreateExpense("Food"),
                DefaultCategoryFactory.CreateIncome("Salary")
            };

            await Context.DefaultCategories.AddRangeAsync(items);
            await SaveAndClearAsync();

            var query = BuildQuery(type: CategoryType.Income);
            var result = await _handler.Handle(query, default);

            result.Items.Should().HaveCount(1);
            result.Items.First().Type.Should().Be("Income");
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldOrderByNameASC()
        {
            var items = new List<DefaultCategory>
            {
                DefaultCategoryFactory.CreateExpense("C"),
                DefaultCategoryFactory.CreateExpense("A"),
                DefaultCategoryFactory.CreateExpense("B")
            };

            await Context.DefaultCategories.AddRangeAsync(items);
            await SaveAndClearAsync();

            var query = BuildQuery(orderByName: false);
            var result = await _handler.Handle(query, default);

            result.Items.Select(x => x.Name).Should().ContainInOrder("A", "B", "C");
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldOrderByNameDESC()
        {
            var items = new List<DefaultCategory>
            {
                DefaultCategoryFactory.CreateExpense("A"),
                DefaultCategoryFactory.CreateExpense("B"),
                DefaultCategoryFactory.CreateExpense("C")
            };

            await Context.DefaultCategories.AddRangeAsync(items);
            await SaveAndClearAsync();

            var query = BuildQuery(orderByName: true);
            var result = await _handler.Handle(query, default);

            result.Items.Select(x => x.Name).Should().ContainInOrder("C", "B", "A");
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldPaginateCorrectly()
        {
            var items = DefaultCategoryFactory.CreateMany(15);
            await Context.DefaultCategories.AddRangeAsync(items);
            await SaveAndClearAsync();

            var query = BuildQuery(pageIndex: 2, pageSize: 5);
            var result = await _handler.Handle(query, default);

            result.Items.Should().HaveCount(5);
            result.CurrentPage.Should().Be(2);
            result.PageSize.Should().Be(5);
            result.TotalItems.Should().Be(15);
        }

        // --------------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNoData()
        {
            var query = BuildQuery();
            var result = await _handler.Handle(query, default);

            result.Items.Should().BeEmpty();
            result.TotalItems.Should().Be(0);
        }
    }
}
