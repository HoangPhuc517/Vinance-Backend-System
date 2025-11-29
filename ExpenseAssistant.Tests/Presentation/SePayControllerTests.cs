using ExpenseAssistant.Application.Commands.SePay;
using ExpenseAssistant.Application.DTOs.Requests.SePay;
using ExpenseAssistant.Application.DTOs.Responses.SePay;
using ExpenseAssistant.Application.Queries.SePay;
using ExpenseAssistant.Presentation.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

			senderMock
				.Setup(x => x.Send(It.IsAny<HandleSePayTransactionWebhookCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync("Transaction processed");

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
		public async Task CheckBankAccount_ShouldReturnUnauthorized_WhenUserIdIsNull()
		{
			// Arrange
			var userContextServiceMock = CreateUserContextServiceMock();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

			var controller = CreateController(userContextServiceMock: userContextServiceMock);

			// Act
			var result = await controller.CheckBankAccount();

			// Assert
			var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
			var response = unauthorizedResult.Value;
			Assert.NotNull(response);
			var hasBankAccountProperty = response.GetType().GetProperty("hasBankAccount");
			Assert.NotNull(hasBankAccountProperty);
			Assert.Equal(false, hasBankAccountProperty.GetValue(response));
		}

		[Fact]
		public async Task CheckBankAccount_ShouldReturnTrue_WhenBankExists()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = CreateUserContextServiceMock();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankNumber = "1234567890"
			};
			await Context.Banks.AddAsync(bank);
			await Context.SaveChangesAsync();

			var controller = CreateController(userContextServiceMock: userContextServiceMock);

			// Act
			var result = await controller.CheckBankAccount();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var hasBankAccountProperty = response.GetType().GetProperty("hasBankAccount");
			Assert.NotNull(hasBankAccountProperty);
			Assert.Equal(true, hasBankAccountProperty.GetValue(response));
		}

		[Fact]
		public async Task CheckBankAccount_ShouldReturnFalse_WhenBankDoesNotExist()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = CreateUserContextServiceMock();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var controller = CreateController(userContextServiceMock: userContextServiceMock);

			// Act
			var result = await controller.CheckBankAccount();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var hasBankAccountProperty = response.GetType().GetProperty("hasBankAccount");
			Assert.NotNull(hasBankAccountProperty);
			Assert.Equal(false, hasBankAccountProperty.GetValue(response));
		}

		[Fact]
		public async Task GenerateQRCode_ShouldReturnQRUrl()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var amount = 100000m;
			var savingGoalId = Guid.NewGuid();
			var expectedQrUrl = "https://qr.sepay.vn/img?acc=123&amount=100000";

			senderMock
				.Setup(x => x.Send(It.IsAny<GenerateQRCodeQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedQrUrl);

			// Act
			var result = await controller.GenerateQRCode(amount, savingGoalId);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var qrUrlProperty = response.GetType().GetProperty("qrUrl");
			Assert.NotNull(qrUrlProperty);
			Assert.Equal(expectedQrUrl, qrUrlProperty.GetValue(response));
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
		public async Task RefreshToken_ShouldThrowBaseException_WhenRefreshTokenIsEmpty()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.RefreshToken(""));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			Assert.Equal("Refresh token is required", ex.ErrorMessage);
		}

		[Fact]
		public async Task RefreshToken_ShouldReturnTokenResponse_WhenValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var refreshToken = "refresh_token";
			var expectedResponse = new SePayTokenResponse
			{
				AccessToken = "new_access_token",
				RefreshToken = "new_refresh_token",
				ExpiresIn = 3600
			};

			sePayServiceMock
				.Setup(x => x.RefreshTokenAsync(refreshToken))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.RefreshToken(refreshToken);

			// Assert
			var actionResult = Assert.IsType<ActionResult<SePayTokenResponse>>(result);
			var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
			Assert.Equal(expectedResponse, okResult.Value);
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
		public async Task GetSubAccounts_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetSubAccounts(1));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetSubAccounts_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var bankAccountId = 123;

			var expectedResponse = new SePaySubAccountsResponse
			{
				Status = "success",
				Data = new List<SubAccountDto>()
			};

			sePayServiceMock
				.Setup(x => x.GetSubAccountsAsync("test_token", bankAccountId, 1, 20))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.GetSubAccounts(bankAccountId);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedResponse, okResult.Value);
		}

		[Fact]
		public async Task GetTransactions_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetTransactions());
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetTransactions_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;

			var expectedResponse = new SePayTransactionsResponse
			{
				Status = "success",
				Data = new List<TransactionDto>()
			};

			sePayServiceMock
				.Setup(x => x.GetTransactionsAsync("test_token", null, null, null, null, null, null, null, 1, 20))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.GetTransactions();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedResponse, okResult.Value);
		}

		[Fact]
		public async Task GetUserInfo_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetUserInfo());
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetUserInfo_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;

			object expectedResponse = new { id = 1, name = "Test User" };

			sePayServiceMock
				.Setup(x => x.GetUserInfoAsync("test_token"))
				.Returns(Task.FromResult(expectedResponse));

			// Act
			var result = await controller.GetUserInfo();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedResponse, okResult.Value);
		}

		[Fact]
		public async Task GetWebhooks_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetWebhooks());
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetWebhooks_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;

			var expectedResponse = new SePayWebhooksResponse
			{
				Status = "success",
				Data = new List<WebhookDto>()
			};

			sePayServiceMock
				.Setup(x => x.GetWebhooksAsync("test_token", null, null, null, 1, 20))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.GetWebhooks();

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(expectedResponse, okResult.Value);
		}

		[Fact]
		public async Task GetWebhookDetails_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.GetWebhookDetails(1));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task GetWebhookDetails_ShouldReturnResponse_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var webhookId = 123;

			var expectedResponse = new SePayWebhookDetailResponse
			{
				Status = "success",
				Data = new WebhookDto()
			};

			sePayServiceMock
				.Setup(x => x.GetWebhookDetailsAsync("test_token", webhookId))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.GetWebhookDetails(webhookId);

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

		[Fact]
		public async Task UpdateWebhook_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();
			var request = new SePayWebhookUpdateRequest();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.UpdateWebhook(1, request));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task UpdateWebhook_ShouldReturnNoContent_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var webhookId = 123;
			var request = new SePayWebhookUpdateRequest();

			var expectedResponse = new SePayWebhookUpdateResponse();

			sePayServiceMock
				.Setup(x => x.UpdateWebhookAsync("test_token", webhookId, request))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.UpdateWebhook(webhookId, request);

			// Assert
			Assert.IsType<NoContentResult>(result);
		}

		[Fact]
		public async Task DeleteWebhook_ShouldThrowBaseException_WhenAccessTokenIsMissing()
		{
			// Arrange
			var controller = CreateController();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.DeleteWebhook(1));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("Access token is required.", ex.ErrorMessage);
		}

		[Fact]
		public async Task DeleteWebhook_ShouldReturnOkWithMessage_WhenAccessTokenIsValid()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var webhookId = 123;

			var expectedResponse = new SePayWebhookDeleteResponse
			{
				Message = "Deleted successfully"
			};

			sePayServiceMock
				.Setup(x => x.DeleteWebhookAsync("test_token", webhookId))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.DeleteWebhook(webhookId);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var messageProperty = response.GetType().GetProperty("message");
			Assert.NotNull(messageProperty);
			Assert.Equal("Deleted successfully", messageProperty.GetValue(response));
		}

		[Fact]
		public async Task DeleteWebhook_ShouldReturnDefaultMessage_WhenResponseMessageIsEmpty()
		{
			// Arrange
			var sePayServiceMock = CreateSePayServiceMock();
			var controller = CreateController(sePayServiceMock: sePayServiceMock);
			var accessToken = "Bearer test_token";
			controller.Request.Headers["Authorization"] = accessToken;
			var webhookId = 123;

			var expectedResponse = new SePayWebhookDeleteResponse
			{
				Message = ""
			};

			sePayServiceMock
				.Setup(x => x.DeleteWebhookAsync("test_token", webhookId))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.DeleteWebhook(webhookId);

			// Assert
			var okResult = Assert.IsType<OkObjectResult>(result);
			var response = okResult.Value;
			Assert.NotNull(response);
			var messageProperty = response.GetType().GetProperty("message");
			Assert.NotNull(messageProperty);
			Assert.Equal("Webhook deleted successfully", messageProperty.GetValue(response));
		}
	}
}

