using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Tests.Application.Utils
{
    public class EstimateCalculatorUltilTests : BaseTest
    {
        private readonly MemoryCache _cache;
        private readonly EstimateCalculatorUltil _sut;
        private readonly Mock<ICategoryUtil> _mockCategoryUtil;
        private readonly Mock<IOptions<List<EstimateCategoriesOptions>>> _options;
        private readonly Mock<IUnitOfWork> _unitOfWork;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _categoryId = Guid.NewGuid();

        public EstimateCalculatorUltilTests()
        {
            _cache = new MemoryCache(new MemoryCacheOptions());
            _mockCategoryUtil = new Mock<ICategoryUtil>();

            _sut = new EstimateCalculatorUltil(_cache, _options.Object, _unitOfWork.Object, _mockCategoryUtil.Object);
            _options = new Mock<IOptions<List<EstimateCategoriesOptions>>>();
        }

        private void MockCategory(string type)
        {
            var cate = new CategoryLookupResponse
            {
                Id = _categoryId,
                Name = "Test",
                Icon = "icon",
                Type = type
            };

            _mockCategoryUtil
                .Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>
                {
                    { _categoryId, cate }
                });
        }

        private void MockMissingCategory()
        {
            _mockCategoryUtil
                .Setup(x => x.GetCategoriesAsync(It.IsAny<List<Guid>>(), _userId))
                .ReturnsAsync(new Dictionary<Guid, CategoryLookupResponse>());
        }

        [Fact]
        public async Task Should_ReturnFromCache_WhenExists()
        {
            var now = new DateTime(2025, 1, 15);
            var cacheKey = $"estimate:{_userId}:{now:yyyy-MM}";

            var expected = new Dictionary<int, decimal> { { 1, 100 } };
            _cache.Set(cacheKey, expected);

            var result = await _sut.GetEstimate(UnitOfWork, now, _userId, _mockCategoryUtil.Object, Mapper);

            Assert.Equal(expected, result);
        }

        [Fact]
        public async Task Should_ReturnEmpty_WhenNoTransactions()
        {
            await ClearDatabaseAsync();
            MockCategory("Expense");

            var now = new DateTime(2025, 1, 10);

            var result = await _sut.GetEstimate(UnitOfWork, now, _userId, _mockCategoryUtil.Object, Mapper);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result.Values, v => Assert.Equal(0, v));
        }

        [Fact]
        public async Task Should_CalculateAverageCorrectly()
        {
            await ClearDatabaseAsync();
            MockCategory("Expense");

            var now = new DateTime(2025, 5, 20);

            Context.Transactions.Add(TransactionFactory.CreateDefault(_userId, _categoryId, 100, new DateTimeOffset(now.Year, 4, 4, 0, 0, 0, TimeSpan.Zero)));
            Context.Transactions.Add(TransactionFactory.CreateDefault(_userId, _categoryId, 200, new DateTimeOffset(now.Year, 3, 5, 0, 0, 0, TimeSpan.Zero)));
            Context.Transactions.Add(TransactionFactory.CreateDefault(_userId, _categoryId, 300, new DateTimeOffset(now.Year, 2, 5, 0, 0, 0, TimeSpan.Zero)));

            await SaveAndClearAsync();

            var result = await _sut.GetEstimate(UnitOfWork, now, _userId, _mockCategoryUtil.Object, Mapper);

            Assert.Equal(100, result[5]);
        }

        [Fact]
        public async Task Should_AssignUnknownCategory_WhenCategoryMissing()
        {
            await ClearDatabaseAsync();
            MockMissingCategory();

            var now = new DateTime(2025, 5, 10);

            Context.Transactions.Add(TransactionFactory.CreateDefault(_userId, _categoryId, 500,
                new DateTimeOffset(now.Year, 4, 3, 0, 0, 0, TimeSpan.Zero)));

            await SaveAndClearAsync();

            var result = await _sut.GetEstimate(UnitOfWork, now, _userId, _mockCategoryUtil.Object, Mapper);

            Assert.Equal(0, result[3]);
        }

        [Fact]
        public async Task Should_FilterOnlyExpenseAndSaving()
        {
            await ClearDatabaseAsync();
            MockCategory("Income");

            var now = new DateTime(2025, 1, 10);

            Context.Transactions.Add(TransactionFactory.CreateDefault(_userId, _categoryId, 999,
                new DateTimeOffset(now.Year, now.Month, 3, 0, 0, 0, TimeSpan.Zero)));

            await SaveAndClearAsync();

            var result = await _sut.GetEstimate(UnitOfWork, now, _userId, _mockCategoryUtil.Object, Mapper);

            Assert.Equal(0, result[3]);
        }

        [Fact]
        public async Task Should_SaveToCache_AfterCalculation()
        {
            await ClearDatabaseAsync();
            MockCategory("Expense");

            var now = new DateTime(2025, 1, 10);

            Context.Transactions.Add(TransactionFactory.CreateDefault(_userId, _categoryId, 100,
                new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero)));

            await SaveAndClearAsync();

            var result = await _sut.GetEstimate(UnitOfWork, now, _userId, _mockCategoryUtil.Object, Mapper);

            var cacheKey = $"estimate:{_userId}:{now:yyyy-MM}";
            Assert.True(_cache.TryGetValue(cacheKey, out _));
        }
    }
}
