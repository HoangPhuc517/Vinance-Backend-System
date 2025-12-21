using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Commands.Gmails;
using ExpenseAssistant.Application.DTOs.Requests.Gmail;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class ProcessWebhookCommandHandlerTest : BaseTest
    {
        private readonly ProcessWebhookCommandHandler _handler;
        private readonly Mock<IBackgroundTaskQueue> _mockTaskQueue;
        private readonly Mock<IServiceScopeFactory> _mockScopeFactory;
        private readonly ILogger<ProcessWebhookCommandHandler> _logger;
        private readonly IOptions<AiModuleOptions> _options;
        private readonly IHttpClientFactory _httpClientFactory;

        public ProcessWebhookCommandHandlerTest()
        {
            _mockTaskQueue = MockingHelper.CreateMock<IBackgroundTaskQueue>();
            _mockScopeFactory = MockingHelper.CreateMock<IServiceScopeFactory>();
            _logger = LoggerFactory.CreateLogger<ProcessWebhookCommandHandler>();

            _handler = new ProcessWebhookCommandHandler(
                _mockTaskQueue.Object,
                _mockScopeFactory.Object,
                _logger,
                _options,
                _httpClientFactory
            );
        }

        [Fact]
        public async Task Handle_ShouldQueueBackgroundWorkItem()
        {
            // Arrange
            Func<CancellationToken, Task>? capturedWorkItem = null;
            _mockTaskQueue
                .Setup(x => x.QueueBackgroundWorkItem(It.IsAny<Func<CancellationToken, Task>>()))
                .Callback<Func<CancellationToken, Task>>(workItem => capturedWorkItem = workItem);

            var payload = new WebhookPayload
            {
                EmailAddress = "test@example.com",
                HistoryId = 12345
            };

            var payloadJson = JsonSerializer.Serialize(payload);
            var command = new ProcessWebhookCommand(payloadJson);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockTaskQueue.Verify(
                x => x.QueueBackgroundWorkItem(It.IsAny<Func<CancellationToken, Task>>()),
                Times.Once);

            capturedWorkItem.Should().NotBeNull();
        }

        [Fact]
        public async Task Handle_ShouldReturnCompletedTask()
        {
            // Arrange
            _mockTaskQueue
                .Setup(x => x.QueueBackgroundWorkItem(It.IsAny<Func<CancellationToken, Task>>()));

            var payload = new WebhookPayload
            {
                EmailAddress = "test@example.com",
                HistoryId = 12345
            };

            var payloadJson = JsonSerializer.Serialize(payload);
            var command = new ProcessWebhookCommand(payloadJson);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
        }
    }
}

