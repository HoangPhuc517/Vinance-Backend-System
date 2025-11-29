using ExpenseAssistant.Application.Commands.Account;
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.Handlers.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Tests.Application.Account
{
	public class Verify2FACommandHandlerTests : BaseTest
	{
		private Mock<UserManager<User>> CreateUserManager()
		{
			var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();
			var identityOptions = new IdentityOptions();
			var optionsAccessor = Options.Create(identityOptions);

			return new Mock<UserManager<User>>(
				userStoreMock.Object,
				optionsAccessor,
				null!, null!, null!, null!, null!, null!, null!);
		}

		private Verify2FACommandHandler CreateHandler(Mock<UserManager<User>> userManagerMock, Mock<IJwtTokenService> jwtTokenServiceMock)
		{
			return new Verify2FACommandHandler(userManagerMock.Object, jwtTokenServiceMock.Object);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserNotFound()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "notfound@example.com",
				OTPCode = "123456"
			};
			var command = new Verify2FACommand(request);

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.Email))
				.ReturnsAsync((User?)null);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
			ex.ErrorMessage.Should().Be("User not found");
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_When2FANotEnabled()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "test@example.com",
				OTPCode = "123456"
			};
			var command = new Verify2FACommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.Email;
			user.TwoFactorEnabled = false;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.Email))
				.ReturnsAsync(user);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
			ex.ErrorMessage.Should().Be("Two-factor authentication is not enabled");
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenOTPIsInvalid()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "test@example.com",
				OTPCode = "000000"
			};
			var command = new Verify2FACommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.Email;
			user.TwoFactorEnabled = true;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.Email))
				.ReturnsAsync(user);

			userManagerMock
				.Setup(x => x.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider, request.OTPCode))
				.ReturnsAsync(false);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
			ex.ErrorMessage.Should().Be("Invalid two-factor authentication code");
		}

		[Fact]
		public async Task Handle_ShouldReturnTokens_WhenOTPIsValid()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "test@example.com",
				OTPCode = "123456"
			};
			var command = new Verify2FACommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.Email;
			user.TwoFactorEnabled = true;
			user.AccessFailedCount = 0;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.Email))
				.ReturnsAsync(user);

			userManagerMock
				.Setup(x => x.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider, request.OTPCode))
				.ReturnsAsync(true);

			jwtTokenServiceMock
				.Setup(x => x.GenerateJwtToken(user))
				.ReturnsAsync("jwt-token");

			jwtTokenServiceMock
				.Setup(x => x.GenerateRefreshToken(user, false))
				.ReturnsAsync("refresh-token");

			userManagerMock
				.Setup(x => x.UpdateAsync(user))
				.ReturnsAsync(IdentityResult.Success);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			result.AccessToken.Should().Be("jwt-token");
			result.RefreshToken.Should().Be("refresh-token");
			result.Require2FA.Should().BeFalse();
			result.Message.Should().Be(SuccessMessages.LOGIN_SUCCESSFUL);

			userManagerMock.VerifyCalled(
				x => x.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider, request.OTPCode),
				Times.Once());

			userManagerMock.VerifyCalled(
				x => x.UpdateAsync(user),
				Times.Once());
		}

		[Fact]
		public async Task Handle_ShouldResetAccessFailedCount_WhenUserHasFailedAttempts()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "test@example.com",
				OTPCode = "123456"
			};
			var command = new Verify2FACommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.Email;
			user.TwoFactorEnabled = true;
			user.AccessFailedCount = 3;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.Email))
				.ReturnsAsync(user);

			userManagerMock
				.Setup(x => x.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider, request.OTPCode))
				.ReturnsAsync(true);

			userManagerMock
				.Setup(x => x.ResetAccessFailedCountAsync(user))
				.ReturnsAsync(IdentityResult.Success);

			jwtTokenServiceMock
				.Setup(x => x.GenerateJwtToken(user))
				.ReturnsAsync("jwt-token");

			jwtTokenServiceMock
				.Setup(x => x.GenerateRefreshToken(user, false))
				.ReturnsAsync("refresh-token");

			userManagerMock
				.Setup(x => x.UpdateAsync(user))
				.ReturnsAsync(IdentityResult.Success);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			result.AccessToken.Should().Be("jwt-token");

			userManagerMock.VerifyCalled(
				x => x.ResetAccessFailedCountAsync(user),
				Times.Once());
		}

		[Fact]
		public async Task Handle_ShouldNotResetAccessFailedCount_WhenUserHasNoFailedAttempts()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var request = new VerifyTwoFactorRequest
			{
				Email = "test@example.com",
				OTPCode = "123456"
			};
			var command = new Verify2FACommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.Email;
			user.TwoFactorEnabled = true;
			user.AccessFailedCount = 0;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.Email))
				.ReturnsAsync(user);

			userManagerMock
				.Setup(x => x.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider, request.OTPCode))
				.ReturnsAsync(true);

			jwtTokenServiceMock
				.Setup(x => x.GenerateJwtToken(user))
				.ReturnsAsync("jwt-token");

			jwtTokenServiceMock
				.Setup(x => x.GenerateRefreshToken(user, false))
				.ReturnsAsync("refresh-token");

			userManagerMock
				.Setup(x => x.UpdateAsync(user))
				.ReturnsAsync(IdentityResult.Success);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			result.AccessToken.Should().Be("jwt-token");

			userManagerMock.VerifyCalled(
				x => x.ResetAccessFailedCountAsync(user),
				Times.Never());
		}
	}
}

