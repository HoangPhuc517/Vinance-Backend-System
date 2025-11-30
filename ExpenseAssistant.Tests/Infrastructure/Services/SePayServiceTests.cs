namespace ExpenseAssistant.Tests.Infrastructure.Services
{
	public class SePayServiceTests : BaseTest
	{
		private SePayService CreateService(
			HttpMessageHandler? httpMessageHandler = null,
			IOptions<SePayOptions>? sePayOptions = null,
			IHttpContextAccessor? httpContextAccessor = null)
		{
			httpMessageHandler ??= new HttpClientHandler();
			var httpClient = new HttpClient(httpMessageHandler);

			if (sePayOptions == null)
			{
				var options = new SePayOptions
				{
					ClientId = "test-client-id",
					ClientSecret = "test-client-secret",
					RedirectUri = "https://test.com/callback",
					BaseUrl = "https://api.sepay.vn",
					OauthUrl = "https://oauth.sepay.vn",
					CallbackDeepLinkUrl = "myapp://callback",
					Scopes = new List<string> { "read", "write" }
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<SePayOptions>>();
				optionsMock.Setup(x => x.Value).Returns(options);
				sePayOptions = optionsMock.Object;
			}

			httpContextAccessor ??= MockingHelper.CreateMock<IHttpContextAccessor>().Object;

			return new SePayService(sePayOptions, httpClient, httpContextAccessor);
		}

		[Fact]
		public void GetAuthorizationUrl_ShouldReturnUrl_WithValidState()
		{
			// Arrange
			var httpContext = new DefaultHttpContext();
			var session = new Mock<ISession>();
			httpContext.Session = session.Object;

			var httpContextAccessor = MockingHelper.CreateMock<IHttpContextAccessor>();
			httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);

			var service = CreateService(httpContextAccessor: httpContextAccessor.Object);

			// Act
			var url = service.GetAuthorizationUrl();

			// Assert
			Assert.NotNull(url);
			Assert.Contains("oauth.sepay.vn/authorize", url);
			Assert.Contains("client_id=test-client-id", url);
			Assert.Contains("redirect_uri=", url);
		}

		[Fact]
		public void SePayService_ShouldBeCreated_WithValidOptions()
		{
			// Arrange & Act
			var service = CreateService();

			// Assert
			Assert.NotNull(service);
		}

	}
}

