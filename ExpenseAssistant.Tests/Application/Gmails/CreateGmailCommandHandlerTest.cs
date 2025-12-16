using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Commands.Gmails;
using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class CreateGmailCommandHandlerTest : BaseTest
    {
        private readonly CreateGmailCommandHandler _handler;
        private readonly Mock<IGmailScannerService> _mockGmailScannerService;
        private readonly ILogger<CreateGmailCommandHandler> _logger;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly string _code = "test-code";
        private readonly string _state = "test-state";

        public CreateGmailCommandHandlerTest()
        {
            _mockGmailScannerService = MockingHelper.CreateMock<IGmailScannerService>();
            _logger = LoggerFactory.CreateLogger<CreateGmailCommandHandler>();

            _handler = new CreateGmailCommandHandler(
                _logger,
                UnitOfWork,
                _mockGmailScannerService.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdCannotBeDecoded()
        {
            // Arrange
            _mockGmailScannerService
                .Setup(x => x.DecodeUserIdFromState(_state))
                .Returns((Guid?)null);

            var command = new CreateGmailCommand(_code, _state);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
            ex.ErrorMessage.Should().NotBeNull();
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsEmpty()
        {
            // Arrange
            _mockGmailScannerService
                .Setup(x => x.DecodeUserIdFromState(_state))
                .Returns(Guid.Empty);

            var command = new CreateGmailCommand(_code, _state);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(command, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task Handle_ShouldUpdateExistingGmail_WhenGmailAlreadyExists()
        {
            // Arrange
            var existingGmail = new GmailBuilder()
                .WithUserId(_userId)
                .WithAddress("test@example.com")
                .WithAccessToken("old-token")
                .WithRefreshToken("old-refresh")
                .WithFullName("Old Name")
                .WithAvatarUrl("old-avatar.jpg")
                .WithIsActive(false)
                .WithTokenExpiry(DateTimeOffset.UtcNow.AddDays(-1))
                .Build();

            await Context.Gmails.AddAsync(existingGmail);
            await SaveAndClearAsync();

            var tokenResponse = new GmailTokenResponse
            {
                AccessToken = "new-token",
                RefreshToken = "new-refresh",
                ExpiresIn = 3600
            };

            var userProfile = new GoogleUserInfoResponse
            {
                Email = "test@example.com",
                Name = "New Name",
                Picture = "new-avatar.jpg"
            };

            _mockGmailScannerService
                .Setup(x => x.DecodeUserIdFromState(_state))
                .Returns(_userId);

            _mockGmailScannerService
                .Setup(x => x.ExchangeCodeForTokenAsync(_code, _state))
                .ReturnsAsync(tokenResponse);

            _mockGmailScannerService
                .Setup(x => x.GetUserProfileAsync(tokenResponse.AccessToken))
                .ReturnsAsync(userProfile);

            var command = new CreateGmailCommand(_code, _state);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(existingGmail.Id);

            var updatedGmail = await Context.Gmails.FindAsync(existingGmail.Id);
            updatedGmail.Should().NotBeNull();
            updatedGmail!.AccessToken.Should().Be("new-token");
            updatedGmail.RefreshToken.Should().Be("new-refresh");
            updatedGmail.FullName.Should().Be("New Name");
            updatedGmail.AvatarUrl.Should().Be("new-avatar.jpg");
            updatedGmail.IsActive.Should().BeTrue();
            updatedGmail.TokenExpiry.Should().BeCloseTo(
                DateTimeOffset.UtcNow.AddSeconds(3600),
                TimeSpan.FromMinutes(1));
        }

        [Fact]
        public async Task Handle_ShouldCreateNewGmail_WhenGmailNotExists()
        {
            // Arrange
            var tokenResponse = new GmailTokenResponse
            {
                AccessToken = "new-token",
                RefreshToken = "new-refresh",
                ExpiresIn = 3600
            };

            var userProfile = new GoogleUserInfoResponse
            {
                Email = "new@example.com",
                Name = "New User",
                Picture = "new-avatar.jpg"
            };

            _mockGmailScannerService
                .Setup(x => x.DecodeUserIdFromState(_state))
                .Returns(_userId);

            _mockGmailScannerService
                .Setup(x => x.ExchangeCodeForTokenAsync(_code, _state))
                .ReturnsAsync(tokenResponse);

            _mockGmailScannerService
                .Setup(x => x.GetUserProfileAsync(tokenResponse.AccessToken))
                .ReturnsAsync(userProfile);

            var command = new CreateGmailCommand(_code, _state);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeEmpty();

            var createdGmail = await Context.Gmails
                .FirstOrDefaultAsync(g => g.Id == result);

            createdGmail.Should().NotBeNull();
            createdGmail!.UserId.Should().Be(_userId);
            createdGmail.Address.Should().Be("new@example.com");
            createdGmail.FullName.Should().Be("New User");
            createdGmail.AvatarUrl.Should().Be("new-avatar.jpg");
            createdGmail.AccessToken.Should().Be("new-token");
            createdGmail.RefreshToken.Should().Be("new-refresh");
            createdGmail.IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task Handle_ShouldRollback_WhenExceptionOccurs()
        {
            // Arrange
            _mockGmailScannerService
                .Setup(x => x.DecodeUserIdFromState(_state))
                .Returns(_userId);

            _mockGmailScannerService
                .Setup(x => x.ExchangeCodeForTokenAsync(_code, _state))
                .ThrowsAsync(new Exception("Network error"));

            var command = new CreateGmailCommand(_code, _state);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _handler.Handle(command, CancellationToken.None));

            // Verify no Gmail was created
            var gmails = await Context.Gmails
                .Where(g => g.UserId == _userId)
                .ToListAsync();

            gmails.Should().BeEmpty();
        }
    }
}

