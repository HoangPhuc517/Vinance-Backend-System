using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Commands.Gmails;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class UpdateGmailIsActiveCommandHandlerTest : BaseTest
    {
        private readonly UpdateGmailIsActiveCommandHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContextService;
        private readonly ILogger<UpdateGmailIsActiveCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _gmailId = Guid.NewGuid();
        private readonly Guid _otherUserId = Guid.NewGuid();

        public UpdateGmailIsActiveCommandHandlerTest()
        {
            _mockUserContextService = MockingHelper.CreateMock<IUserContextService>();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), _userId);

            _logger = LoggerFactory.CreateLogger<UpdateGmailIsActiveCommandHandler>();

            _handler = new UpdateGmailIsActiveCommandHandler(
                UnitOfWork,
                _mockUserContextService.Object,
                _logger
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            // Arrange
            _mockUserContextService.SetupReturn(x => x.GetUserId(), null);

            var command = new UpdateGmailIsActiveCommand(_gmailId, true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
            ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsEmpty()
        {
            // Arrange
            _mockUserContextService.SetupReturn(x => x.GetUserId(), Guid.Empty);

            var command = new UpdateGmailIsActiveCommand(_gmailId, true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailNotFound()
        {
            // Arrange
            var command = new UpdateGmailIsActiveCommand(_gmailId, true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.ErrorMessage.Should().Be("Không tìm thấy Gmail đã liên kết.");
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailIsDeleted()
        {
            // Arrange
            var gmail = new GmailBuilder()
                .WithId(_gmailId)
                .WithUserId(_userId)
                .WithAddress("test@example.com")
                .WithIsActive(true)
                .WithDeletedTime(DateTimeOffset.UtcNow)
                .Build();

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var command = new UpdateGmailIsActiveCommand(_gmailId, false);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailNotBelongToUser()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_otherUserId, "test@example.com");
            gmail.Id = _gmailId;

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var command = new UpdateGmailIsActiveCommand(_gmailId, false);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status403Forbidden);
            ex.ErrorMessage.Should().Be("Bạn không có quyền cập nhật Gmail này.");
        }

        [Fact]
        public async Task Handle_ShouldUpdateIsActive_WhenValid()
        {
            // Arrange
            var gmail = new GmailBuilder()
                .WithId(_gmailId)
                .WithUserId(_userId)
                .WithAddress("test@example.com")
                .WithIsActive(true)
                .Build();

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var command = new UpdateGmailIsActiveCommand(_gmailId, false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();

            var updatedGmail = await Context.Gmails.FindAsync(_gmailId);
            updatedGmail.Should().NotBeNull();
            updatedGmail!.IsActive.Should().BeFalse();
        }

        [Fact]
        public async Task Handle_ShouldUpdateIsActiveToTrue_WhenValid()
        {
            // Arrange
            var gmail = GmailFactory.CreateInactive(_userId, "test@example.com");
            gmail.Id = _gmailId;

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var command = new UpdateGmailIsActiveCommand(_gmailId, true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();

            var updatedGmail = await Context.Gmails.FindAsync(_gmailId);
            updatedGmail.Should().NotBeNull();
            updatedGmail!.IsActive.Should().BeTrue();
        }
    }
}

