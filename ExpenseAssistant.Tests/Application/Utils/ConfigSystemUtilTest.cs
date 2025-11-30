using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Tests.Application.Utils
{
    public class ConfigSystemUtilTest : BaseTest
    {
        private readonly ConfigSystemUtil _configUtil;
        private readonly IMemoryCache _memoryCache;
        private const string CachePrefix = "SYSCONFIG_";

        public ConfigSystemUtilTest()
        {
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _configUtil = new ConfigSystemUtil(UnitOfWork, _memoryCache);
        }

        // -------------------------
        // Cache HIT
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsCachedValue_WhenCacheHit()
        {
            var key = "cachedKey";
            var cacheKey = CachePrefix + key;
            _memoryCache.Set(cacheKey, 123);

            var result = await _configUtil.GetAsync<int>(key, defaultValue: 0);

            Assert.Equal(123, result);
        }

        // -------------------------
        // Cache MISS + DB: int
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsParsedInt_WhenInDb()
        {
            var key = "intKey";
            var cfg = new SystemConfig
            {
                Key = key,
                Value = "42",
                ValueType = "int",
                Category = "General",
                Description = ""
            };
            await Context.SystemConfigs.AddAsync(cfg);
            await SaveAndClearAsync();

            var result = await _configUtil.GetAsync<int>(key, defaultValue: 0);

            Assert.Equal(42, result);

            Assert.True(_memoryCache.TryGetValue(CachePrefix + key, out object cached));
            Assert.IsType<int>(cached);
            Assert.Equal(42, (int)cached);
        }

        // -------------------------
        // Cache MISS + DB: bool
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsParsedBool_WhenInDb()
        {
            var key = "boolKey";
            var cfg = new SystemConfig
            {
                Key = key,
                Value = "true",
                ValueType = "bool",
                Category = "General",
                Description = ""
            };
            await Context.SystemConfigs.AddAsync(cfg);
            await SaveAndClearAsync();

            var result = await _configUtil.GetAsync<bool>(key, defaultValue: false);

            Assert.True(result);
            Assert.True(_memoryCache.TryGetValue(CachePrefix + key, out object cached));
            Assert.IsType<bool>(cached);
            Assert.True((bool)cached);
        }

        // -------------------------
        // Cache MISS + DB: datetime
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsParsedDateTime_WhenInDb()
        {
            var key = "dtKey";
            var dt = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);
            var cfg = new SystemConfig
            {
                Key = key,
                Value = dt.ToString("o"),
                ValueType = "datetime",
                Category = "General",
                Description = ""
            };
            await Context.SystemConfigs.AddAsync(cfg);
            await SaveAndClearAsync();

            var result = await _configUtil.GetAsync<DateTime>(key, defaultValue: DateTime.MinValue);

            Assert.Equal(dt, result.ToUniversalTime());
            Assert.True(_memoryCache.TryGetValue(CachePrefix + key, out object cached));
            Assert.IsType<DateTime>(cached);
        }

        // -------------------------
        // Cache MISS + DB: string
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsString_WhenInDb()
        {
            var key = "stringKey";
            var cfg = new SystemConfig
            {
                Key = key,
                Value = "hello",
                ValueType = "string",
                Category = "General",
                Description = ""
            };
            await Context.SystemConfigs.AddAsync(cfg);
            await SaveAndClearAsync();

            var result = await _configUtil.GetAsync<string>(key, defaultValue: "def");

            Assert.Equal("hello", result);
            Assert.True(_memoryCache.TryGetValue(CachePrefix + key, out object cached));
            Assert.IsType<string>(cached);
            Assert.Equal("hello", (string)cached);
        }

        // -------------------------
        // Parse fails -> default
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsDefault_WhenParseFails()
        {
            var key = "badIntKey";
            var cfg = new SystemConfig
            {
                Key = key,
                Value = "notanint",
                ValueType = "int",
                Category = "General",
                Description = ""
            };
            await Context.SystemConfigs.AddAsync(cfg);
            await SaveAndClearAsync();

            var result = await _configUtil.GetAsync<int>(key, defaultValue: 7);

            Assert.Equal(7, result);
            // ensure not cached (Parse returned null => default returned)
            Assert.False(_memoryCache.TryGetValue(CachePrefix + key, out _));
        }

        // -------------------------
        // Key not found -> default
        // -------------------------
        [Fact]
        public async Task GetAsync_ReturnsDefault_WhenKeyNotFound()
        {
            var result = await _configUtil.GetAsync<string>("no-such-key", defaultValue: "xyz");
            Assert.Equal("xyz", result);
        }

        // -------------------------
        // SetAsync: key exists -> update DB and remove cache
        // -------------------------
        [Fact]
        public async Task SetAsync_UpdatesDbAndRemovesCache_WhenKeyExists()
        {
            var key = "toUpdate";
            var cfg = new SystemConfig
            {
                Key = key,
                Value = "old",
                ValueType = "string",
                Category = "General",
                Description = ""
            };
            await Context.SystemConfigs.AddAsync(cfg);
            await SaveAndClearAsync();

            _memoryCache.Set(CachePrefix + key, "old");

            await _configUtil.SetAsync(key, "new");

            var updated = await Context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == key);
            Assert.NotNull(updated);
            Assert.Equal("new", updated!.Value);

            Assert.False(_memoryCache.TryGetValue(CachePrefix + key, out _));
        }

        // -------------------------
        // SetAsync: key not exists -> nothing happens (no throw)
        // -------------------------
        [Fact]
        public async Task SetAsync_DoesNothing_WhenKeyNotExists()
        {
            var key = "missing-key";
            // ensure key not in DB
            var exists = await Context.SystemConfigs.AnyAsync(x => x.Key == key);
            Assert.False(exists);

            _memoryCache.Set(CachePrefix + "other", "v");

            await _configUtil.SetAsync(key, "whatever");

            exists = await Context.SystemConfigs.AnyAsync(x => x.Key == key);
            Assert.False(exists);

            Assert.True(_memoryCache.TryGetValue(CachePrefix + "other", out object otherVal));
            Assert.Equal("v", otherVal);
        }
    }
}
