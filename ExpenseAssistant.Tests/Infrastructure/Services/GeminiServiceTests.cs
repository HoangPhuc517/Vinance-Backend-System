
namespace ExpenseAssistant.Tests.Infrastructure.Services
{
	public class GeminiServiceTests : BaseTest
	{
		private GeminiService CreateService(
			HttpMessageHandler? httpMessageHandler = null,
			IOptions<GeminiOptions>? geminiOptions = null)
		{
			httpMessageHandler ??= new HttpClientHandler();
			var httpClient = new HttpClient(httpMessageHandler);

			if (geminiOptions == null)
			{
				var options = new GeminiOptions
				{
					ApiKey = "test-api-key",
					ModelId = "gemini-2.5-flash",
					Endpoint = "generateContent",
					BaseAddress = "https://generativelanguage.googleapis.com/v1beta/models"
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<GeminiOptions>>();
				optionsMock.Setup(x => x.Value).Returns(options);
				geminiOptions = optionsMock.Object;
			}

			return new GeminiService(httpClient, geminiOptions);
		}

		[Fact]
		public async Task ClassifyExpensesAsync_ShouldReturnJsonResponse_WhenRequestIsValid()
		{
			// Arrange
			var responseJson = @"{
				""candidates"": [{
					""content"": {
						""parts"": [{
							""text"": ""{\""total\"": 100000, \""detail\"": [], \""advice\"": \""Test advice\""}""
						}]
					}
				}]
			}";

			var handler = new MockHttpMessageHandler();
			handler.SetupResponse(responseJson, HttpStatusCode.OK);

			var service = CreateService(httpMessageHandler: handler);
			var prompt = "Test prompt";
			var emotion = "strict";
			var categories = new List<CategoryDefine>
			{
				new CategoryDefine { Id = Guid.NewGuid(), Name = "Food" }
			};

			// Act
			var result = await service.ClassifyExpensesAsync(prompt, emotion, categories);

			// Assert
			Assert.NotNull(result);
			Assert.Contains("total", result);
		}

		[Fact]
		public async Task ClassifyExpensesAsync_ShouldThrowBaseException_WhenApiReturnsError()
		{
			// Arrange
			var errorResponse = @"{""error"": {""message"": ""Invalid API key""}}";
			var handler = new MockHttpMessageHandler();
			handler.SetupResponse(errorResponse, HttpStatusCode.BadRequest);

			var service = CreateService(httpMessageHandler: handler);
			var prompt = "Test prompt";
			var emotion = "strict";
			var categories = new List<CategoryDefine>();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => 
				service.ClassifyExpensesAsync(prompt, emotion, categories));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
		}

		[Fact]
		public void GeminiService_ShouldBeCreated_WithValidOptions()
		{
			// Arrange & Act
			var service = CreateService();

			// Assert
			Assert.NotNull(service);
		}
	}
}

