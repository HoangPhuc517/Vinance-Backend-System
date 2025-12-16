using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Queries.Gmails;
using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class GetStoredMessageContentQueryHandlerTest : BaseTest
    {
        private readonly GetStoredMessageContentQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContextService;
        private readonly Mock<IGmailScannerService> _mockGmailScannerService;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _otherUserId = Guid.NewGuid();
        private readonly Guid _gmailId = Guid.NewGuid();
        private readonly string _messageId = "test-message-id-123";

        public GetStoredMessageContentQueryHandlerTest()
        {
            _mockUserContextService = MockingHelper.CreateMock<IUserContextService>();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), _userId);

            _mockGmailScannerService = MockingHelper.CreateMock<IGmailScannerService>();

            _handler = new GetStoredMessageContentQueryHandler(
                UnitOfWork,
                _mockUserContextService.Object,
                _mockGmailScannerService.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenMessageNotFound()
        {
            // Arrange
            var query = new GetStoredMessageContentQuery(_messageId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.ErrorMessage.Should().Be("Không tìm thấy email.");
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailIsNotActive()
        {
            // Arrange
            var gmail = GmailFactory.CreateInactive(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var message = GmailMessageFactory.CreateDefault(_gmailId, _messageId);
            message.Gmail = gmail;

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var query = new GetStoredMessageContentQuery(_messageId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenMessageNotBelongToUser()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_otherUserId, "other@example.com");
            gmail.Id = _gmailId;

            var message = GmailMessageFactory.CreateDefault(_gmailId, _messageId);
            message.Gmail = gmail;

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var query = new GetStoredMessageContentQuery(_messageId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status403Forbidden);
            ex.ErrorMessage.Should().Be("Bạn không có quyền xem email này.");
        }

        [Fact]
        public async Task Handle_ShouldReturnMessageContent_WhenValid()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var message = GmailMessageFactory.CreateDefault(_gmailId, _messageId, "Test Subject");
            message.Gmail = gmail;

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var expectedContent = new GmailMessageContentResponse
            {
                Subject = "Test Subject",
                From = "test@example.com",
                Html = "<html><body>Test HTML content</body></html>"
            };

            _mockGmailScannerService
                .Setup(x => x.GetMessageContentAsync(_gmailId, _messageId))
                .ReturnsAsync(expectedContent);

            var query = new GetStoredMessageContentQuery(_messageId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Subject.Should().Be(message.Subject);
            result.From.Should().Be(message.From);
            result.Html.Should().Be(expectedContent.Html);

            _mockGmailScannerService.Verify(
                x => x.GetMessageContentAsync(_gmailId, _messageId),
                Times.Once);
        }
    }
}

