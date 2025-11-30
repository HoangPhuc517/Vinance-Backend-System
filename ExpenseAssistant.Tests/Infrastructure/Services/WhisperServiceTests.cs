namespace ExpenseAssistant.Tests.Infrastructure.Services
{
	public class WhisperServiceTests : BaseTest
	{
		private WhisperService CreateService(IOptions<WhisperOptions>? options = null)
		{
			if (options == null)
			{
				var whisperOptions = new WhisperOptions
				{
					ModelPath = "https://api.example.com/whisper",
					Secret = "test-secret"
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<WhisperOptions>>();
				optionsMock.Setup(x => x.Value).Returns(whisperOptions);
				options = optionsMock.Object;
			}

			return new WhisperService(options);
		}

		
		[Fact]
		public void WhisperService_ShouldBeCreated_WithValidOptions()
		{
			// Arrange & Act
			var service = CreateService();

			// Assert
			Assert.NotNull(service);
		}

		private IFormFile CreateMockFormFile(string fileName, string contentType)
		{
			var content = "fake audio content";
			var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
			var formFile = new Mock<IFormFile>();
			formFile.Setup(f => f.FileName).Returns(fileName);
			formFile.Setup(f => f.ContentType).Returns(contentType);
			formFile.Setup(f => f.Length).Returns(stream.Length);
			formFile.Setup(f => f.OpenReadStream()).Returns(stream);
			return formFile.Object;
		}
	}
}

