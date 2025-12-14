using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Commands.Gmails;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class DeleteGmailMessageCommandHandlerTest : BaseTest
    {
        private readonly DeleteGmailMessageCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContextService;
        private readonly ILogger<DeleteGmailMessageCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _otherUserId = Guid.NewGuid();
        private readonly Guid _gmailId = Guid.NewGuid();
        private readonly string _messageId = "test-message-id-123";

        public DeleteGmailMessageCommandHandlerTest()
        {
            _mockUserContextService = MockingHelper.CreateMock<IUserContextService>();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), _userId);

            _logger = LoggerFactory.CreateLogger<DeleteGmailMessageCommandHandler>();

            _handler = new DeleteGmailMessageCommandHandler(
                UnitOfWork,
                _mockUserContextService.Object,
                _logger
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenMessageNotFound()
        {
            // Arrange
            var command = new DeleteGmailMessageCommand(_messageId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.ErrorMessage.Should().Be("Không tìm thấy email.");
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenMessageNotBelongToUser()
        {
            // Arrange
            var gmail = new GmailBuilder()
                .WithId(_gmailId)
                .WithUserId(_otherUserId)
                .WithAddress("other@example.com")
                .Build();

            var message = new GmailMessageBuilder()
                .WithGmail(gmail)
                .WithMessageId(_messageId)
                .Build();

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var command = new DeleteGmailMessageCommand(_messageId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status403Forbidden);
            ex.ErrorMessage.Should().Be("Bạn không có quyền xóa email này.");
        }

        [Fact]
        public async Task Handle_ShouldDeleteMessage_WhenValid()
        {
            // Arrange
            var gmail = new GmailBuilder()
                .WithId(_gmailId)
                .WithUserId(_userId)
                .WithAddress("test@example.com")
                .Build();

            var message = new GmailMessageBuilder()
                .WithGmail(gmail)
                .WithMessageId(_messageId)
                .Build();

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var command = new DeleteGmailMessageCommand(_messageId);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();

            var deletedMessage = await Context.GmailMessages.FindAsync(message.Id);
            deletedMessage.Should().BeNull();
        }

        [Fact]
        public async Task Handle_ShouldDeleteCorrectMessage_WhenMultipleMessagesExist()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var message1 = new GmailMessageBuilder()
                .WithGmail(gmail)
                .WithMessageId(_messageId)
                .WithSubject("Test Subject 1")
                .WithFrom("test1@example.com")
                .Build();

            var message2 = new GmailMessageBuilder()
                .WithGmailId(_gmailId)
                .WithMessageId("other-message-id")
                .WithSubject("Test Subject 2")
                .WithFrom("test2@example.com")
                .Build();

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddRangeAsync(message1, message2);
            await SaveAndClearAsync();

            var command = new DeleteGmailMessageCommand(_messageId);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();

            var deletedMessage = await Context.GmailMessages.FindAsync(message1.Id);
            deletedMessage.Should().BeNull();

            var remainingMessage = await Context.GmailMessages.FindAsync(message2.Id);
            remainingMessage.Should().NotBeNull();
        }
    }
}

