
namespace ExpenseAssistant.Tests.Presentation
{
	public class SePayControllerTests : BaseTest
	{
		private Mock<ISender> CreateSenderMock()
		{
			return MockingHelper.CreateMock<ISender>();
		}

		private Mock<ISePayService> CreateSePayServiceMock()
		{
			return MockingHelper.CreateMock<ISePayService>();
		}

		private Mock<IUserContextService> CreateUserContextServiceMock()
		{
			return MockingHelper.CreateMock<IUserContextService>();
		}

		private SePayController CreateController(
			Mock<ISePayService>? sePayServiceMock = null,
			Mock<ISender>? senderMock = null,
			Mock<IUserContextService>? userContextServiceMock = null,
			IUnitOfWork? unitOfWork = null)
		{
			sePayServiceMock ??= CreateSePayServiceMock();
			senderMock ??= CreateSenderMock();
			userContextServiceMock ??= CreateUserContextServiceMock();
			unitOfWork ??= UnitOfWork;

			var logger = LoggerFactory.CreateLogger<SePayController>();

			var controller = new SePayController(
				sePayServiceMock.Object,
				logger,
				senderMock.Object,
				userContextServiceMock.Object,
				unitOfWork);

			// Setup HttpContext for controller
			var httpContext = new DefaultHttpContext();
			controller.ControllerContext = new ControllerContext
			{
				HttpContext = httpContext
			};

			return controller;
		}

		[Fact]
		public void GetAuthorizationUrl_ShouldReturnOAuthUrl()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var expectedUrl = "https://sepay.vn/oauth/authorize";
			sePayServiceMock.Setup(x => x.GetAuthorizationUrl()).Returns(expectedUrl);

			var controller = CreateController(sePayServiceMock: sePayServiceMock);

			// Act
			var result = controller.GetAuthorizationUrl();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var oauthUrlProperty = response.GetType().GetProperty("oauthUrl");
			Assert.NotNull(oauthUrlProperty);
			Assert.Equal(expectedUrl, oauthUrlProperty.GetValue(response));
		}

		[Fact]
		public async Task ReceiveTransactionWebhook_ShouldReturnOk()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var webhookRequest = new SePayTransactionWebhookRequest
			{
				Id = 1,
				TransferAmount = 100000
			};

			//senderMock
			//	.Setup(x => x.Send(It.IsAny<HandleSePayTransactionWebhookCommand>(), It.IsAny<CancellationToken>()))
			//	.ReturnsAsync("Transaction processed");

			// Act
			var result = await controller.ReceiveTransactionWebhook(webhookRequest);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var messageProperty = response.GetType().GetProperty("message");
			Assert.NotNull(messageProperty);
			Assert.Equal("Webhook received and processed successfully", messageProperty.GetValue(response));
		}


		[Fact]
		public async Task LinkBankAccount_ShouldReturnBankId()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var request = new SePayLinkBankAccountRequest
			{
				AccessToken = "access_token",
				RefreshToken = "refresh_token",
				BankAccountId = 123
			};
			var expectedBankId = Guid.NewGuid();
			var expectedResponse = new SePayLinkBankAccountResponse
			{
				BankId = expectedBankId
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<LinkBankAccountCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.LinkBankAccount(request);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedBankId, okResult.Value);
		}

		[Fact]
		public async Task ExchangeCodeForToken_ShouldRedirect()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var code = "test_code";
			var state = "test_state";
			var expectedRedirectUrl = "myapp://callback?token=abc123";

			senderMock
				.Setup(x => x.Send(It.IsAny<ExchangeCodeForTokenCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedRedirectUrl);

			// Act
			var result = await controller.ExchangeCodeForToken(code, state);

			// Assert
			var redirectResult = Assert.IsType<RedirectResult>(result);
			Assert.Equal(expectedRedirectUrl, redirectResult.Url);
		}



		[Fact]
		public async Task GetBankAccounts_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetBankAccounts());
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetBankAccounts_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;

			var expectedResponse = new SePayBankAccountsResponse
			{
				Status = "success",
				Data = new List<BankAccountDto>()
			};

			sePayServiceMock
				.Setup(x => x.GetBankAccountsAsync("test_token", 1, 20))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.GetBankAccounts();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedResponse, okResult.Value);
		}

		[Fact]
		public async Task GetBankAccountDetails_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetBankAccountDetails(1));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetBankAccountDetails_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var bankAccountId = 123;

			var expectedResponse = new SePayBankAccountDetailResponse
			{
				Status = "success",
				Data = new BankAccountDto()
			};

			sePayServiceMock
				.Setup(x => x.GetBankAccountDetailsAsync("test_token", bankAccountId))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.GetBankAccountDetails(bankAccountId);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedResponse, okResult.Value);
		}





		[Fact]
		public async Task CreateWebhook_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();
			var request = new SePayWebhookCreateRequest();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.CreateWebhook(request));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task CreateWebhook_ShouldReturnWebhookId_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var request = new SePayWebhookCreateRequest();
			var expectedWebhookId = 123;

			var expectedResponse = new SePayWebhookCreateResponse
			{
				Id = expectedWebhookId
			};

			sePayServiceMock
				.Setup(x => x.CreateWebhookAsync("test_token", request))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.CreateWebhook(request);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedWebhookId, okResult.Value);
		}


	}
}

