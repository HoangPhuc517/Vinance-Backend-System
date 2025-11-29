using ExpenseAssistant.Application.Handlers.SystemConfigs;

namespace ExpenseAssistant.Tests.Application.SystemConfigs
{
    public class SystemConfigListQueryHandlerTest : BaseTest
    {
        private readonly Mock<ILogger<SystemConfigListQueryHandler>> _mockLogger;

        public SystemConfigListQueryHandlerTest()
        {
            _mockLogger = new Mock<ILogger<SystemConfigListQueryHandler>>();
        }

        private SystemConfigListQueryHandler CreateHandler()
        {
            return new SystemConfigListQueryHandler(
                UnitOfWork,
                Mapper,
                _mockLogger.Object
            );
        }

        private async Task<SystemConfig> CreateConfig(string key, string value)
        {
            var config = new SystemConfig
            {
                Key = key,
                Value = value,
                ValueType = "string",
                Category = "General",
                Description = ""
            };

            await Context.SystemConfigs.AddAsync(config);
            await SaveAndClearAsync();
            return config;
        }

        // -------------------------------------------------------------
        // CASE 1 — Lấy danh sách thành công
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnList_WhenDataExists()
        {
            await ClearDatabaseAsync();
            await CreateConfig("Theme", "Dark");
            await CreateConfig("Language", "VN");

            var handler = CreateHandler();
            var query = new SystemConfigsQuery(new GetSystemConfigRequest
            {
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, default);

            result.Items.Should().HaveCount(2);
            result.TotalItems.Should().Be(2);
        }

        // -------------------------------------------------------------
        // CASE 2 — Không có dữ liệu → trả về rỗng
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNoData()
        {
            await ClearDatabaseAsync();

            var handler = CreateHandler();
            var query = new SystemConfigsQuery(new GetSystemConfigRequest());

            var result = await handler.Handle(query, default);

            result.Items.Should().BeEmpty();
            result.TotalItems.Should().Be(0);
        }

        // -------------------------------------------------------------
        // CASE 3 — Lọc theo keyword
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldFilterByKeyword()
        {
            await ClearDatabaseAsync();
            await CreateConfig("ThemeDark", "1");
            await CreateConfig("ThemeLight", "0");
            await CreateConfig("Language", "VN");

            var handler = CreateHandler();
            var query = new SystemConfigsQuery(new GetSystemConfigRequest
            {
                KeyWord = "Theme",
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, default);

            result.Items.Should().HaveCount(2);
            result.Items.All(x => x.Key.Contains("Theme")).Should().BeTrue();
        }

        // -------------------------------------------------------------
        // CASE 4 — Phân trang đúng
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldPaginateCorrectly()
        {
            await ClearDatabaseAsync();

            for (int i = 0; i < 15; i++)
                await CreateConfig($"Key{i}", $"Value{i}");

            var handler = CreateHandler();
            var query = new SystemConfigsQuery(new GetSystemConfigRequest
            {
                PageIndex = 2,
                PageSize = 10
            });

            var result = await handler.Handle(query, default);

            result.Items.Should().HaveCount(5);
            result.CurrentPage.Should().Be(2);
            result.TotalItems.Should().Be(15);
        }
    }
}
