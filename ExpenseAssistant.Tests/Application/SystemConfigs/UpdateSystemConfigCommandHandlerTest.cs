using ExpenseAssistant.Application.Handlers.SystemConfigs;

namespace ExpenseAssistant.Tests.Application.SystemConfigs
{
    public class UpdateSystemConfigCommandHandlerTest : BaseTest
    {
        private readonly Mock<IConfigSystemUtil> _mockConfigSystemUtil;
        private readonly Mock<ILogger<UpdateSystemConfigCommandHandler>> _mockLogger;

        public UpdateSystemConfigCommandHandlerTest()
        {
            _mockConfigSystemUtil = new Mock<IConfigSystemUtil>();
            _mockLogger = new Mock<ILogger<UpdateSystemConfigCommandHandler>>();
        }

        private UpdateSystemConfigCommandHandler CreateHandler()
        {
            return new UpdateSystemConfigCommandHandler(
                UnitOfWork,
                _mockLogger.Object,
                _mockConfigSystemUtil.Object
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
        // CASE 1 — Update thành công
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldUpdateConfig_WhenKeyExists()
        {
            await ClearDatabaseAsync();

            await CreateConfig("Theme", "Light");

            _mockConfigSystemUtil
                .Setup(x => x.SetAsync("Theme", "Dark"))
                .Returns(Task.CompletedTask);

            var handler = CreateHandler();
            var command = new UpdateSystemConfigCommand("Theme", "Dark");

            await handler.Handle(command, default);

            _mockConfigSystemUtil.Verify(
                x => x.SetAsync("Theme", "Dark"),
                Times.Once
            );
        }

        // -------------------------------------------------------------
        // CASE 2 — Key không tồn tại → throw 404
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrowNotFound_WhenKeyDoesNotExist()
        {
            await ClearDatabaseAsync();

            var handler = CreateHandler();
            var command = new UpdateSystemConfigCommand("UnknownKey", "Value");

            Func<Task> act = async () => await handler.Handle(command, default);

            var ex = await act.Should().ThrowAsync<BaseException>();
            ex.Which.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.Which.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageNotFound);
        }

        // -------------------------------------------------------------
        // CASE 3 — Lỗi util → throw Exception
        // -------------------------------------------------------------
        [Fact]
        public async Task Handle_ShouldThrowException_WhenUtilFails()
        {
            await ClearDatabaseAsync();
            await CreateConfig("Theme", "Light");

            _mockConfigSystemUtil
                .Setup(x => x.SetAsync("Theme", "Dark"))
                .ThrowsAsync(new Exception("Update failed"));

            var handler = CreateHandler();
            var command = new UpdateSystemConfigCommand("Theme", "Dark");

            Func<Task> act = async () => await handler.Handle(command, default);

            await act.Should().ThrowAsync<Exception>();
        }
    }
}
