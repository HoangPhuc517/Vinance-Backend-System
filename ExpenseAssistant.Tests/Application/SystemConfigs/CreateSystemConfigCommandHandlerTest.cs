using ExpenseAssistant.Application.Handlers.SystemConfigs;

namespace ExpenseAssistant.Tests.Application.SystemConfigs
{
    public class CreateSystemConfigCommandHandlerTest : BaseTest
    {
        private readonly Mock<ILogger<CreateSystemConfigCommandHandler>> _mockLogger;

        public CreateSystemConfigCommandHandlerTest()
        {
            _mockLogger = new Mock<ILogger<CreateSystemConfigCommandHandler>>();
        }

        private CreateSystemConfigCommandHandler CreateHandler()
        {
            return new CreateSystemConfigCommandHandler(
                UnitOfWork,
                Mapper,
                _mockLogger.Object
            );
        }

        // -------------------------------------------------------------
        // CASE 1 — Tạo thành công
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldCreateSystemConfig_WhenSuccess()
        {
            await ClearDatabaseAsync();

            var handler = CreateHandler();

            var request = new SystemConfigRequest
            {
                Key = "Theme",
                Value = "Dark",
                ValueType = "string",
                Category = "UI",
                Description = "Dark mode"
            };

            var command = new CreateSystemConfigCommand(request);

            await handler.Handle(command, default);

            var config = Context.SystemConfigs.FirstOrDefault();
            config.Should().NotBeNull();

            config!.Key.Should().Be("Theme");
            config.Value.Should().Be("Dark");
            config.ValueType.Should().Be("string");
            config.Category.Should().Be("UI");
            config.Description.Should().Be("Dark mode");
        }

        // -------------------------------------------------------------
        // CASE 2 — Lỗi trong InsertAsync 
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrowException_WhenDatabaseFails()
        {
            await ClearDatabaseAsync();

            var handler = CreateHandler();

            var request = new SystemConfigRequest
            {
                Key = null!,
                Value = "Test",
                ValueType = "string",
                Category = "General",
                Description = "Invalid key test"
            };

            var command = new CreateSystemConfigCommand(request);

            Func<Task> act = async () => await handler.Handle(command, default);

            await act.Should().ThrowAsync<Exception>();
        }
    }
}
