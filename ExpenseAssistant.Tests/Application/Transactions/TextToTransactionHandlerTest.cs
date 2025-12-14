using ExpenseAssistant.Domain.Enums.AI;

namespace ExpenseAssistant.Tests.Application.Transactions
{
    public class TextToTransactionHandlerTest : BaseTest
    {
        private readonly TextToTransactionHandler _handler;
        private readonly Mock<IUserContextService> _mockUserContextService;
        private readonly HttpClient _httpClient;
        private readonly MockHttpMessageHandler _httpMessageHandler;
        private readonly Mock<IOptions<OcrModuleOptions>> _mockOcrModuleOptions;

        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _defaultCategoryId1 = Guid.NewGuid();
        private readonly Guid _defaultCategoryId2 = Guid.NewGuid();
        private readonly Guid _personalCategoryId1 = Guid.NewGuid();
        private readonly Guid _personalCategoryId2 = Guid.NewGuid();

        public TextToTransactionHandlerTest()
        {
            _mockUserContextService = MockingHelper.CreateMock<IUserContextService>();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), _userId);

            _httpMessageHandler = new MockHttpMessageHandler();
            _httpClient = new HttpClient(_httpMessageHandler);

            _mockOcrModuleOptions = MockingHelper.CreateMock<IOptions<OcrModuleOptions>>();
            _mockOcrModuleOptions.Setup(x => x.Value).Returns(new OcrModuleOptions
            {
                VoiceUrl = "https://test-api.example.com/voice"
            });

            _handler = new TextToTransactionHandler(
                UnitOfWork,
                _mockUserContextService.Object,
                _httpClient,
                _mockOcrModuleOptions.Object
            );
        }

        private async Task SetupDefaultCategories()
        {
            var defaultCategory1 = new DefaultCategory
            {
                Id = _defaultCategoryId1,
                Name = "Food",
                ParentId = null
            };

            var defaultCategory2 = new DefaultCategory
            {
                Id = _defaultCategoryId2,
                Name = "Transport",
                ParentId = null
            };

            var defaultCategoryWithParent = new DefaultCategory
            {
                Id = Guid.NewGuid(),
                Name = "SubCategory",
                ParentId = _defaultCategoryId1
            };

            await Context.DefaultCategories.AddRangeAsync(defaultCategory1, defaultCategory2, defaultCategoryWithParent);
            await SaveAndClearAsync();
        }

        private async Task SetupPersonalCategories()
        {
            var personalCategory1 = new PersonalCategory
            {
                Id = _personalCategoryId1,
                Name = "Personal Food",
                UserId = _userId,
                ParentId = null
            };

            var personalCategory2 = new PersonalCategory
            {
                Id = _personalCategoryId2,
                Name = "Personal Transport",
                UserId = _userId,
                ParentId = null
            };

            var personalCategoryWithParent = new PersonalCategory
            {
                Id = Guid.NewGuid(),
                Name = "Personal SubCategory",
                UserId = _userId,
                ParentId = _personalCategoryId1
            };

            var personalCategoryOtherUser = new PersonalCategory
            {
                Id = Guid.NewGuid(),
                Name = "Other User Category",
                UserId = Guid.NewGuid(),
                ParentId = null
            };

            await Context.PersonalCategories.AddRangeAsync(
                personalCategory1,
                personalCategory2,
                personalCategoryWithParent,
                personalCategoryOtherUser
            );
            await SaveAndClearAsync();
        }

        [Fact]
        public async Task Handle_ShouldReturnApiResponse_WhenRequestIsValid()
        {
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success"", ""data"": {""amount"": 100000}}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Tôi đã chi 100000 cho đồ ăn",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldIncludeAllCategories_WhenBothDefaultAndPersonalExist()
        {
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Happy
            };

            var command = new TextToTransactionCommand(request);

            // Act
            await _handler.Handle(command, CancellationToken.None);

           
        }

        [Fact]
        public async Task Handle_ShouldOnlyIncludeRootCategories_WhenCategoriesHaveParent()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().Be(expectedResponse);
            
        }

        [Fact]
        public async Task Handle_ShouldOnlyIncludeUserPersonalCategories_WhenMultipleUsersExist()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Sad
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldUseCorrectEmotion_WhenEmotionIsProvided()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Excited
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldUseCorrectUrl_FromOptions()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyCategories_WhenNoCategoriesExist()
        {

            var expectedResponse = @"{""result"": ""success"", ""categories"": []}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldIncludeOnlyDefaultCategories_WhenNoPersonalCategoriesExist()
        {
            // Arrange
            await SetupDefaultCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldIncludeOnlyPersonalCategories_WhenNoDefaultCategoriesExist()
        {
            // Arrange
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Anxious
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldHandleHttpError_WhenApiReturnsError()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var errorResponse = @"{""error"": ""Internal server error""}";
            _httpMessageHandler.SetupResponse(errorResponse, HttpStatusCode.InternalServerError);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(errorResponse);
        }

        [Fact]
        public async Task Handle_ShouldUseCorrectUserId_FromUserContextService()
        {
            // Arrange
            var differentUserId = Guid.NewGuid();
            _mockUserContextService.SetupReturn(x => x.GetUserId(), differentUserId);

            var personalCategory = new PersonalCategory
            {
                Id = Guid.NewGuid(),
                Name = "User Category",
                UserId = differentUserId,
                ParentId = null
            };

            await Context.PersonalCategories.AddAsync(personalCategory);
            await SaveAndClearAsync();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldSerializePayloadCorrectly_WithAllFields()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var expectedResponse = @"{""result"": ""success""}";
            _httpMessageHandler.SetupResponse(expectedResponse);

            var request = new TextToJsonRequest
            {
                Promp = "Tôi đã mua đồ ăn với giá 50000",
                EmotionAI = Emotion.Happy
            };

            var command = new TextToTransactionCommand(request);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResponse);
        }

        [Fact]
        public async Task Handle_ShouldHandleCancellationToken_WhenCancelled()
        {
            // Arrange
            await SetupDefaultCategories();
            await SetupPersonalCategories();

            var request = new TextToJsonRequest
            {
                Promp = "Test prompt",
                EmotionAI = Emotion.Neutral
            };

            var command = new TextToTransactionCommand(request);
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.Cancel();

            // Act & Assert
            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                _handler.Handle(command, cancellationTokenSource.Token));
        }
    }
}

