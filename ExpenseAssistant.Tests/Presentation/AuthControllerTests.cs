using ExpenseAssistant.Application.Commands.Account;
using ExpenseAssistant.Application.DTOs.Requests;
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.DTOs.Responses.Auth;
using ExpenseAssistant.Domain.Enums;
using ExpenseAssistant.Domain.Options;
using ExpenseAssistant.Presentation.Controllers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace ExpenseAssistant.Tests.Presentation
{
	public class AuthControllerTests : BaseTest
	{
		private Mock<ISender> CreateSenderMock()
		{
			return MockingHelper.CreateMock<ISender>();
		}

		private Mock<IJwtTokenService> CreateJwtTokenServiceMock()
		{
			return MockingHelper.CreateMock<IJwtTokenService>();
		}

		private Mock<IUserContextService> CreateUserContextServiceMock()
		{
			return MockingHelper.CreateMock<IUserContextService>();
		}

		private Mock<UserManager<User>> CreateUserManagerMock()
		{
			var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();
			var identityOptions = new IdentityOptions();
			var optionsAccessor = Options.Create(identityOptions);

			return new Mock<UserManager<User>>(
				userStoreMock.Object,
				optionsAccessor,
				null!, null!, null!, null!, null!, null!, null!);
		}

		private Mock<IOptions<OAuthOptions>> CreateOAuthOptionsMock()
		{
			var oauthOptions = new OAuthOptions
			{
				CallbackDeepLinkUrl = "https://example.com/callback"
			};
			var mock = MockingHelper.CreateMock<IOptions<OAuthOptions>>();
			mock.Setup(x => x.Value).Returns(oauthOptions);
			return mock;
		}

		private AuthController CreateController(
			Mock<ISender>? senderMock = null,
			Mock<IJwtTokenService>? jwtTokenServiceMock = null,
			Mock<IUserContextService>? userContextServiceMock = null,
			Mock<UserManager<User>>? userManagerMock = null,
			Mock<IOptions<OAuthOptions>>? oauthOptionsMock = null)
		{
			senderMock ??= CreateSenderMock();
			jwtTokenServiceMock ??= CreateJwtTokenServiceMock();
			userContextServiceMock ??= CreateUserContextServiceMock();
			userManagerMock ??= CreateUserManagerMock();
			oauthOptionsMock ??= CreateOAuthOptionsMock();

			var controller = new AuthController(
				senderMock.Object,
				jwtTokenServiceMock.Object,
				userContextServiceMock.Object,
				userManagerMock.Object,
				oauthOptionsMock.Object);

			// Setup HttpContext for controller
			var httpContext = new DefaultHttpContext();
			controller.ControllerContext = new ControllerContext
			{
				HttpContext = httpContext
			};

			// Setup UrlHelper with a simple mock
			var urlHelperMock = new Mock<IUrlHelper>();
			urlHelperMock.Setup(x => x.Action(It.IsAny<Microsoft.AspNetCore.Mvc.Routing.UrlActionContext>()))
				.Returns("/api/auth/oauth-callback");
			controller.Url = urlHelperMock.Object;

			return controller;
		}

		[Fact]
		public async Task Login_ShouldReturnAuthenResponse()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);

			var request = new LoginRequest
			{
				Email = "test@example.com",
				Password = "Password1!"
			};

			var expectedResponse = new AuthenResponse
			{
				AccessToken = "access-token",
				RefreshToken = "refresh-token",
				Require2FA = false,
				Message = SuccessMessages.LOGIN_SUCCESSFUL
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.Login(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<AuthenResponse>>(result);
			Assert.Equal(expectedResponse, actionResult.Value);
		}

		[Fact]
		public async Task RegisterAccount_ShouldReturnString()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);

			var request = new RegisterRequest
			{
				FullName = "Test User",
				Email = "test@example.com",
				PhoneNumber = "0123456789",
				Password = "Password1!"
			};

			var expectedResult = Guid.NewGuid().ToString();

			senderMock
				.Setup(x => x.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.RegisterAccount(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<string>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task ConfirmEmail_ShouldReturnString()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);

			var request = new ConfirmEmailRequest
			{
				email = "test@example.com",
				token = "confirmation-token"
			};

			var expectedResult = SuccessMessages.SuccessMessageConfirmEmail;

			senderMock
				.Setup(x => x.Send(It.IsAny<ConfirmEmailCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.ConfirmEmail(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<string>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public void OAuthLogin_ShouldReturnChallenge()
		{
			// Arrange
			var controller = CreateController();
			var provider = OAuthProvider.Google;

			// Act
			var result = controller.OAuthLogin(provider);

			// Assert
			Assert.IsType<ChallengeResult>(result);
		}

		[Fact]
		public async Task OAuthCallback_ShouldRedirectToErrorUrl_WhenAuthenticationFails()
		{
			// Arrange
			var oauthOptionsMock = CreateOAuthOptionsMock();
			var controller = CreateController(oauthOptionsMock: oauthOptionsMock);

			var httpContext = controller.ControllerContext.HttpContext;
			var authServiceMock = new Mock<IAuthenticationService>();
			
			var failedResult = AuthenticateResult.Fail("Authentication failed");
			authServiceMock
				.Setup(x => x.AuthenticateAsync(httpContext, It.IsAny<string>()))
				.ReturnsAsync(failedResult);

			httpContext.RequestServices = new ServiceCollection()
				.AddSingleton(authServiceMock.Object)
				.BuildServiceProvider();

			var provider = OAuthProvider.Google;

			// Act
			var result = await controller.OAuthCallback(provider);

			// Assert
			var redirectResult = Assert.IsType<RedirectResult>(result);
			Assert.Contains("error", redirectResult.Url);
			// URL is escaped, so check for "Google" instead of full message
			Assert.Contains("Google", redirectResult.Url);
		}

		[Fact]
		public async Task OAuthCallback_ShouldRedirectToSuccessUrl_WhenAuthenticationSucceeds()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var oauthOptionsMock = CreateOAuthOptionsMock();
			var controller = CreateController(senderMock: senderMock, oauthOptionsMock: oauthOptionsMock);

			var httpContext = controller.ControllerContext.HttpContext;
			var authServiceMock = new Mock<IAuthenticationService>();

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.Email, "test@example.com"),
				new Claim(ClaimTypes.NameIdentifier, "google123")
			};
			var identity = new ClaimsIdentity(claims, "Test");
			var principal = new ClaimsPrincipal(identity);
			var ticket = new AuthenticationTicket(principal, "Test");
			var successResult = AuthenticateResult.Success(ticket);

			authServiceMock
				.Setup(x => x.AuthenticateAsync(httpContext, It.IsAny<string>()))
				.ReturnsAsync(successResult);

			httpContext.RequestServices = new ServiceCollection()
				.AddSingleton(authServiceMock.Object)
				.BuildServiceProvider();

			var provider = OAuthProvider.Google;
			var expectedResponse = new AuthenResponse
			{
				AccessToken = "access-token",
				RefreshToken = "refresh-token",
				Require2FA = false,
				Message = SuccessMessages.GOOGLE_LOGIN_SUCCESSFUL
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<OAuthLoginCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.OAuthCallback(provider);

			// Assert
			var redirectResult = Assert.IsType<RedirectResult>(result);
			Assert.Contains("accessToken", redirectResult.Url);
			Assert.Contains("refreshToken", redirectResult.Url);
		}

		[Fact]
		public async Task VerifyTwoFactor_ShouldReturnAuthenResponse()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "test@example.com",
				OTPCode = "123456"
			};

			var expectedResponse = new AuthenResponse
			{
				AccessToken = "access-token",
				RefreshToken = "refresh-token",
				Require2FA = false,
				Message = SuccessMessages.LOGIN_SUCCESSFUL
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<Verify2FACommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.VerifyTwoFactor(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<AuthenResponse>>(result);
			Assert.Equal(expectedResponse, actionResult.Value);
		}

		[Fact]
		public async Task EnableTwoFactor_ShouldReturnString()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);

			var request = new ChangeTwoFactorRequest
			{
				Email = "test@example.com",
				Enable = true
			};

			var expectedResult = "Two-factor authentication enabled successfully";

			senderMock
				.Setup(x => x.Send(It.IsAny<Change2FACommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.EnableTwoFactor(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<string>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task RefreshToken_ShouldReturnAuthenResponse()
		{
			// Arrange
			var jwtTokenServiceMock = CreateJwtTokenServiceMock();
			var controller = CreateController(jwtTokenServiceMock: jwtTokenServiceMock);

			var request = new RefreshTokenRequest
			{
				RefreshToken = "refresh-token"
			};

			var expectedResponse = new AuthenResponse
			{
				AccessToken = "new-access-token",
				RefreshToken = "new-refresh-token",
				Require2FA = false,
				Message = SuccessMessages.SUCCESS
			};

			jwtTokenServiceMock
				.Setup(x => x.RefreshTokenAsync(request.RefreshToken, It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResponse);

			// Act
			var result = await controller.RefreshToken(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<AuthenResponse>>(result);
			Assert.Equal(expectedResponse, actionResult.Value);
		}

		[Fact]
		public async Task Logout_ShouldThrowBaseException_WhenUserIdIsNull()
		{
			// Arrange
			var userContextServiceMock = CreateUserContextServiceMock();
			var controller = CreateController(userContextServiceMock: userContextServiceMock);

			userContextServiceMock
				.Setup(x => x.GetUserId())
				.Returns((Guid?)null);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.Logout());
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
		}

		[Fact]
		public async Task Logout_ShouldThrowBaseException_WhenUserIdIsEmpty()
		{
			// Arrange
			var userContextServiceMock = CreateUserContextServiceMock();
			var controller = CreateController(userContextServiceMock: userContextServiceMock);

			userContextServiceMock
				.Setup(x => x.GetUserId())
				.Returns(Guid.Empty);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.Logout());
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal(ErrorMessages.ErrorMessageUnauthorized, ex.ErrorMessage);
		}

		[Fact]
		public async Task Logout_ShouldThrowBaseException_WhenUserNotFound()
		{
			// Arrange
			var userContextServiceMock = CreateUserContextServiceMock();
			var userManagerMock = CreateUserManagerMock();
			var controller = CreateController(
				userContextServiceMock: userContextServiceMock,
				userManagerMock: userManagerMock);

			var userId = Guid.NewGuid();

			userContextServiceMock
				.Setup(x => x.GetUserId())
				.Returns(userId);

			userManagerMock
				.Setup(x => x.FindByIdAsync(userId.ToString()))
				.ReturnsAsync((User?)null);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => controller.Logout());
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			Assert.Equal(ErrorMessages.USER_NOT_FOUND, ex.ErrorMessage);
		}

		[Fact]
		public async Task Logout_ShouldReturnSuccess_WhenRequestIsValid()
		{
			// Arrange
			var userContextServiceMock = CreateUserContextServiceMock();
			var userManagerMock = CreateUserManagerMock();
			var jwtTokenServiceMock = CreateJwtTokenServiceMock();
			var controller = CreateController(
				userContextServiceMock: userContextServiceMock,
				userManagerMock: userManagerMock,
				jwtTokenServiceMock: jwtTokenServiceMock);

			var userId = Guid.NewGuid();
			var user = UserFactory.CreateDefault();
			user.Id = userId;

			userContextServiceMock
				.Setup(x => x.GetUserId())
				.Returns(userId);

			userManagerMock
				.Setup(x => x.FindByIdAsync(userId.ToString()))
				.ReturnsAsync(user);

			jwtTokenServiceMock
				.Setup(x => x.RevokeRefreshTokenAsync(user))
				.Returns(Task.CompletedTask);

			userManagerMock
				.Setup(x => x.UpdateAsync(user))
				.ReturnsAsync(IdentityResult.Success);

			// Act
			var result = await controller.Logout();

			// Assert
			var actionResult = Assert.IsType<ActionResult<string>>(result);
			var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
			var response = okResult.Value;
			Assert.NotNull(response);

			jwtTokenServiceMock.VerifyCalled(
				x => x.RevokeRefreshTokenAsync(user),
				Times.Once());

			userManagerMock.VerifyCalled(
				x => x.UpdateAsync(user),
				Times.Once());
		}
	}
}

