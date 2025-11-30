namespace ExpenseAssistant.Tests.Application.Utils
{
    public class CategoryUtilTest : BaseTest
    {
        private readonly CategoryUtil _util;

        public CategoryUtilTest()
        {
            _util = new CategoryUtil(UnitOfWork);
        }

        // -------------------------------------------------------
        // 1. GetCategoryAsync — Guid.Empty
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoryAsync_ShouldReturnUnknown_WhenIdEmpty()
        {
            var result = await _util.GetCategoryAsync(Guid.Empty);

            Assert.NotNull(result);
            Assert.Equal("Không xác định", result!.Name);
        }

        // -------------------------------------------------------
        // 2. GetCategoryAsync — Default category
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoryAsync_ShouldReturnDefaultCategory_WhenExists()
        {
            var cate = DefaultCategoryFactory.CreateExpense("Food");
            Context.DefaultCategories.Add(cate);
            await SaveAndClearAsync();

            var result = await _util.GetCategoryAsync(cate.Id);

            Assert.NotNull(result);
            Assert.Equal(cate.Name, result!.Name);
            Assert.False(result.IsPersonal);
        }

        // -------------------------------------------------------
        // 3. GetCategoryAsync — Personal category
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoryAsync_ShouldReturnPersonalCategory_WhenExists()
        {
            var userId = Guid.NewGuid();
            var cate = PersonalCategoryFactory.CreateExpense(userId, "Coffee");
            Context.PersonalCategories.Add(cate);
            await SaveAndClearAsync();

            var result = await _util.GetCategoryAsync(cate.Id);

            Assert.NotNull(result);
            Assert.Equal(cate.Name, result!.Name);
            Assert.True(result.IsPersonal);
        }

        // -------------------------------------------------------
        // 4. GetCategoryAsync — Not found
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoryAsync_ShouldReturnUnknown_WhenNotFound()
        {
            var id = Guid.NewGuid();

            var result = await _util.GetCategoryAsync(id);

            Assert.NotNull(result);
            Assert.Equal("Không xác định", result!.Name);
        }

        // -------------------------------------------------------
        // 5. GetCategoriesAsync — Empty input
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoriesAsync_ShouldReturnEmpty_WhenIdListEmpty()
        {
            var result = await _util.GetCategoriesAsync(new List<Guid>(), Guid.NewGuid());

            Assert.Empty(result);
        }

        // -------------------------------------------------------
        // 6. GetCategoriesAsync — Return both default + personal
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoriesAsync_ShouldReturnBothDefaultAndPersonal()
        {
            var userId = Guid.NewGuid();

            var d1 = DefaultCategoryFactory.CreateExpense("Food");
            var p1 = PersonalCategoryFactory.CreateExpense(userId, "Custom Food");

            Context.DefaultCategories.Add(d1);
            Context.PersonalCategories.Add(p1);

            await SaveAndClearAsync();

            var ids = new List<Guid> { d1.Id, p1.Id };

            var result = await _util.GetCategoriesAsync(ids, userId);

            Assert.Equal(2, result.Count);
            Assert.True(result[p1.Id].IsPersonal);
        }

        // -------------------------------------------------------
        // 7. GetCategoriesAsync — userId filter works
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoriesAsync_ShouldFilterPersonalByUserId()
        {
            var userA = Guid.NewGuid();
            var userB = Guid.NewGuid();

            var personalA = PersonalCategoryFactory.CreateExpense(userA, "A Category");
            var personalB = PersonalCategoryFactory.CreateExpense(userB, "B Category");

            Context.PersonalCategories.AddRange(personalA, personalB);
            await SaveAndClearAsync();

            var ids = new List<Guid> { personalA.Id, personalB.Id };

            var result = await _util.GetCategoriesAsync(ids, userA);

            Assert.Single(result);
            Assert.True(result.ContainsKey(personalA.Id));
        }

        // -------------------------------------------------------
        // 9. GetCategoriesByUserIdAsync — return both
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoriesByUserIdAsync_ShouldReturnDefaultAndPersonal()
        {
            var userId = Guid.NewGuid();

            var d1 = DefaultCategoryFactory.CreateExpense("Food");
            var p1 = PersonalCategoryFactory.CreateExpense(userId, "Coffee");

            Context.DefaultCategories.Add(d1);
            Context.PersonalCategories.Add(p1);
            await SaveAndClearAsync();

            var result = await _util.GetCategoriesByUserIdAsync(userId);

            Assert.Contains(result, x => x.Name == d1.Name && !x.IsPersonal);
            Assert.Contains(result, x => x.Name == p1.Name && x.IsPersonal);
        }

        // -------------------------------------------------------
        // 10. GetCategoriesByUserIdAsync — only default when user has no personal
        // -------------------------------------------------------
        [Fact]
        public async Task GetCategoriesByUserIdAsync_ShouldReturnOnlyDefault_WhenNoPersonal()
        {
            var userId = Guid.NewGuid();

            var d1 = DefaultCategoryFactory.CreateExpense("Food");
            var d2 = DefaultCategoryFactory.CreateExpense("Bills");

            Context.DefaultCategories.AddRange(d1, d2);
            await SaveAndClearAsync();

            var result = await _util.GetCategoriesByUserIdAsync(userId);

            Assert.Equal(2, result.Count);
            Assert.All(result, x => Assert.False(x.IsPersonal));
        }
    }
}
