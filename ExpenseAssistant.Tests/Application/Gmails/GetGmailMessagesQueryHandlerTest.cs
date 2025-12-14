using ExpenseAssistant.Application.Handlers.Gmails;
using ExpenseAssistant.Application.Queries.Gmails;

namespace ExpenseAssistant.Tests.Application.Gmails
{
    public class GetGmailMessagesQueryHandlerTest : BaseTest
    {
        private readonly GetGmailMessagesQueryHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContextService;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _otherUserId = Guid.NewGuid();
        private readonly Guid _gmailId = Guid.NewGuid();
        private readonly Guid _categoryId1 = Guid.NewGuid();
        private readonly Guid _categoryId2 = Guid.NewGuid();

        public GetGmailMessagesQueryHandlerTest()
        {
            _mockUserContextService = MockingHelper.CreateMock<IUserContextService>();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), _userId);

            _handler = new GetGmailMessagesQueryHandler(
                UnitOfWork,
                _mockUserContextService.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserIdIsNull()
        {
            // Arrange
            _mockUserContextService.SetupReturn(x => x.GetUserId(), null);

            var query = new GetGmailMessagesQuery(_gmailId);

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

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailNotFound()
        {
            // Arrange
            var query = new GetGmailMessagesQuery(_gmailId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
            ex.ErrorMessage.Should().Be("Không tìm thấy Gmail hoặc bạn không có quyền.");
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailNotBelongToUser()
        {
            // Arrange
            var gmail = new Gmail
            {
                Id = _gmailId,
                UserId = _otherUserId,
                Address = "other@example.com",
                AccessToken = "token",
                RefreshToken = "refresh",
                IsActive = true
            };

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenGmailIsNotActive()
        {
            // Arrange
            var gmail = GmailFactory.CreateInactive(_userId, "test@example.com");
            gmail.Id = _gmailId;

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _handler.Handle(query, CancellationToken.None));

            ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoMessagesExist()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            await Context.Gmails.AddAsync(gmail);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ShouldReturnMessagesOrderedByCreatedTimeDescending()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var baseDate = DateTimeOffset.UtcNow;
            var message1 = GmailMessageFactory.CreateWithDate(_gmailId, baseDate.AddDays(-2));
            message1.messageId = "msg1";
            message1.Subject = "Subject 1";
            message1.From = "from1@example.com";

            var message2 = GmailMessageFactory.CreateWithDate(_gmailId, baseDate.AddDays(-1));
            message2.messageId = "msg2";
            message2.Subject = "Subject 2";
            message2.From = "from2@example.com";

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddRangeAsync(message1, message2);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().HaveCount(2);
            result[0].MessageId.Should().Be("msg2");
            result[1].MessageId.Should().Be("msg1");
        }

        [Fact]
        public async Task Handle_ShouldMapDefaultCategory_WhenCategoryExists()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var defaultCategory = new DefaultCategoryBuilder()
                .WithName("Food")
                .WithIcon("food-icon")
                .WithType("Expense")
                .Build();
            defaultCategory.Id = _categoryId1;

            var message = GmailMessageFactory.CreateWithCategory(_gmailId, _categoryId1, 100000);
            message.messageId = "msg1";
            message.Subject = "Subject 1";
            message.From = "from1@example.com";
            message.Note = "Test note";

            await Context.DefaultCategories.AddAsync(defaultCategory);
            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().HaveCount(1);
            var messageResponse = result.First();
            messageResponse.Category.Should().NotBeNull();
            messageResponse.Category!.Id.Should().Be(_categoryId1);
            messageResponse.Category.Name.Should().Be("Food");
            messageResponse.Category.Icon.Should().Be("food-icon");
            messageResponse.Category.Type.Should().Be("Expense");
            messageResponse.Amount.Should().Be(100000);
            messageResponse.Note.Should().Be("Test note");
        }

        [Fact]
        public async Task Handle_ShouldMapPersonalCategory_WhenCategoryExists()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var personalCategory = new PersonalCategoryBuilder()
                .WithUserId(_userId)
                .WithName("Personal Food")
                .WithIcon("personal-icon")
                .WithType("Expense")
                .Build();
            personalCategory.Id = _categoryId2;

            var message = GmailMessageFactory.CreateWithCategory(_gmailId, _categoryId2);
            message.messageId = "msg1";
            message.Subject = "Subject 1";
            message.From = "from1@example.com";

            await Context.PersonalCategories.AddAsync(personalCategory);
            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().HaveCount(1);
            var messageResponse = result.First();
            messageResponse.Category.Should().NotBeNull();
            messageResponse.Category!.Id.Should().Be(_categoryId2);
            messageResponse.Category.Name.Should().Be("Personal Food");
            messageResponse.Category.Icon.Should().Be("personal-icon");
            messageResponse.Category.Type.Should().Be("Expense");
        }

        [Fact]
        public async Task Handle_ShouldReturnNullCategory_WhenCategoryNotExists()
        {
            // Arrange
            var gmail = GmailFactory.CreateDefault(_userId, "test@example.com");
            gmail.Id = _gmailId;

            var message = GmailMessageFactory.CreateDefault(_gmailId, "msg1", "Subject 1");
            message.From = "from1@example.com";

            await Context.Gmails.AddAsync(gmail);
            await Context.GmailMessages.AddAsync(message);
            await SaveAndClearAsync();

            var query = new GetGmailMessagesQuery(_gmailId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().HaveCount(1);
            result.First().Category.Should().BeNull();
        }
    }
}

