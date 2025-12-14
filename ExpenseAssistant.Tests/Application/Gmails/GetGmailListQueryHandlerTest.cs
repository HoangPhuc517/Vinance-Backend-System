using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Queries.Gmails;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class GetGmailListQueryHandlerTest : BaseTest
    {
        private readonly GetGmailListQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContextService;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _otherUserId = Guid.NewGuid();

        public GetGmailListQueryHandlerTest()
        {
            _mockUserContextService = MockingHelper.CreateMock<IUserContextService>();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), _userId);

            _handler = new GetGmailListQueryHandler(
                UnitOfWork,
                _mockUserContextService.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            // Arrange
            _mockUserContextService.SetupReturn(x => x.GetUserId(), null);

            var query = new GetGmailListQuery();

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
            ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUnauthorized);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsEmpty()
        {
            // Arrange
            _mockUserContextService.SetupReturn(x => x.GetUserId(), Guid.Empty);

            var query = new GetGmailListQuery();

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoGmailsExist()
        {
            // Arrange
            var query = new GetGmailListQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyUserGmails_WhenMultipleUsersExist()
        {
            // Arrange
            var gmail1 = GmailFactory.CreateWithFullInfo(_userId, "user1@example.com", "User One", "avatar1.jpg");
            var gmail2 = new GmailBuilder()
                .WithUserId(_userId)
                .WithAddress("user1_2@example.com")
                .WithFullName("User One Second")
                .WithIsActive(false)
                .Build();
            var gmail3 = GmailFactory.CreateDefault(_otherUserId, "user2@example.com");

            await Context.Gmails.AddRangeAsync(gmail1, gmail2, gmail3);
            await SaveAndClearAsync();

            var query = new GetGmailListQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().OnlyContain(g => g.Id == gmail1.Id || g.Id == gmail2.Id);
        }

        [Fact]
        public async Task Handle_ShouldExcludeDeletedGmails()
        {
            // Arrange
            var gmail1 = GmailFactory.CreateDefault(_userId, "active@example.com");
            var gmail2 = GmailFactory.CreateDeleted(_userId, "deleted@example.com");

            await Context.Gmails.AddRangeAsync(gmail1, gmail2);
            await SaveAndClearAsync();

            var query = new GetGmailListQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.First().Id.Should().Be(gmail1.Id);
        }

        [Fact]
        public async Task Handle_ShouldReturnCorrectProperties()
        {
            // Arrange
            var gmail = GmailFactory.CreateWithFullInfo(_userId, "test@example.com", "Test User", "avatar.jpg");

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var query = new GetGmailListQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().HaveCount(1);
            var gmailResponse = result.First();
            gmailResponse.Id.Should().Be(gmail.Id);
            gmailResponse.Address.Should().Be(gmail.Address);
            gmailResponse.FullName.Should().Be(gmail.FullName);
            gmailResponse.AvatarUrl.Should().Be(gmail.AvatarUrl);
            gmailResponse.IsActive.Should().Be(gmail.IsActive);
        }
    }
}

