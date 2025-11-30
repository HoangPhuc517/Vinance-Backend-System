using ExpenseAssistant.Application.Commands.Account;
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.Handlers.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Tests.Application.Account
{
	public class LoginCommandHandlerTests
    {
        private static (LoginCommandHandler handler,
            Mock<UserManager<User>> userManagerMock,
            Mock<SignInManager<User>> signInManagerMock,
            Mock<IJwtTokenService> jwtTokenServiceMock,
            Mock<ISMSService> smsServiceMock,
            Mock<IConfigSystemUtil> configSystemMock,
            Mock<IUnitOfWork> unitOfWorkMock,
            DatabaseContext context) CreateHandler()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new DatabaseContext(options);

            var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();
            var userManagerMock = new Mock<UserManager<User>>(
                userStoreMock.Object,
                null!, null!, null!, null!, null!, null!, null!, null!);

            var contextAccessor = new Mock<IHttpContextAccessor>();
            var userPrincipalFactory = new Mock<IUserClaimsPrincipalFactory<User>>();
            var optionsAccessor = Options.Create(new IdentityOptions());
            var logger = MockingHelper.CreateMock<ILogger<SignInManager<User>>>();
            var schemes = new Mock<IAuthenticationSchemeProvider>();
            var confirmation = new Mock<IUserConfirmation<User>>();

            var signInManagerMock = new Mock<SignInManager<User>>(
                userManagerMock.Object,
                contextAccessor.Object,
                userPrincipalFactory.Object,
                optionsAccessor,
                logger.Object,
                schemes.Object,
                confirmation.Object);

            var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
            var smsServiceMock = MockingHelper.CreateMock<ISMSService>();
            var configSystemMock = MockingHelper.CreateMock<IConfigSystemUtil>();
            var unitOfWorkMock = MockingHelper.CreateMock<IUnitOfWork>();

            unitOfWorkMock
                .Setup(u => u.GetRepository<User>())
                .Returns(new GenericRepository<User>(context));

            unitOfWorkMock
                .Setup(u => u.SaveAsync())
                .Returns(context.SaveChangesAsync());

            var handler = new LoginCommandHandler(
                userManagerMock.Object,
                signInManagerMock.Object,
                jwtTokenServiceMock.Object,
                smsServiceMock.Object,
                configSystemMock.Object,
                unitOfWorkMock.Object);

            return (handler, userManagerMock, signInManagerMock, jwtTokenServiceMock, smsServiceMock, configSystemMock, unitOfWorkMock, context);
        }

        [Fact]
        public async Task Handle_ShouldReturnTokens_WhenLoginSuccessful()
        {
            // Arrange
            var (handler, userManagerMock, signInManagerMock, jwtTokenServiceMock, _, configSystemMock, unitOfWorkMock, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password1!",
                RememberMe = true
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = true;
            user.AccessFailedCount = 1;
            user.LockoutEnabled = true;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            signInManagerMock
                .Setup(x => x.PasswordSignInAsync(user, loginRequest.Password, false, It.IsAny<bool>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

            jwtTokenServiceMock
                .Setup(x => x.GenerateJwtToken(user))
                .ReturnsAsync("access-token");

            jwtTokenServiceMock
                .Setup(x => x.GenerateRefreshToken(user, loginRequest.RememberMe))
                .ReturnsAsync("refresh-token");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.AccessToken.Should().Be("access-token");
            result.RefreshToken.Should().Be("refresh-token");
            result.Require2FA.Should().BeFalse();
            result.Message.Should().Be(SuccessMessages.LOGIN_SUCCESSFUL);

            userManagerMock.VerifyCalled(
                x => x.ResetAccessFailedCountAsync(user),
                Times.Once());

            unitOfWorkMock.VerifyCalled(
                x => x.SaveAsync(),
                Times.Once());
        }

        [Fact]
        public async Task Handle_ShouldReturnRequire2FA_WhenTwoFactorIsRequired()
        {
            // Arrange
            var (handler, userManagerMock, signInManagerMock, _, smsServiceMock, configSystemMock, unitOfWorkMock, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password1!",
                RememberMe = false
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = true;
            user.PhoneNumber = "0123456789";
            user.LockoutEnabled = true;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            signInManagerMock
                .Setup(x => x.PasswordSignInAsync(user, loginRequest.Password, false, It.IsAny<bool>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.TwoFactorRequired);

            userManagerMock
                .Setup(x => x.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider))
                .ReturnsAsync("123456");

            smsServiceMock
                .Setup(x => x.SendTwoFactorCodeAsync(user.PhoneNumber!, "123456"))
                .ReturnsAsync("OTP sent");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Require2FA.Should().BeTrue();
            result.Message.Should().Be("OTP sent");

            unitOfWorkMock.VerifyCalled(
                x => x.SaveAsync(),
                Times.Once());
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenUserLockedOut()
        {
            // Arrange
            var (handler, userManagerMock, signInManagerMock, _, _, configSystemMock, _, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password1!"
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = true;
            user.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(5);

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            signInManagerMock
                .Setup(x => x.PasswordSignInAsync(user, loginRequest.Password, false, It.IsAny<bool>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.LockedOut);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WithRemainingAttempts_WhenPasswordIncorrectAndLockoutEnabled()
        {
            // Arrange
            var (handler, userManagerMock, signInManagerMock, _, _, configSystemMock, _, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "WrongPassword!"
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = true;
            user.AccessFailedCount = 2;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            signInManagerMock
                .Setup(x => x.PasswordSignInAsync(user, loginRequest.Password, false, It.IsAny<bool>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                handler.Handle(command, CancellationToken.None));

            ex.Message.Should().Contain("Mật khẩu không đúng. Bạn còn");
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenPasswordIncorrectAndLockoutDisabled()
        {
            // Arrange
            var (handler, userManagerMock, signInManagerMock, _, _, configSystemMock, _, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "WrongPassword!"
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(false);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = true;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            signInManagerMock
                .Setup(x => x.PasswordSignInAsync(user, loginRequest.Password, false, It.IsAny<bool>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                handler.Handle(command, CancellationToken.None));

            ex.Message.Should().Be("Mật khẩu không đúng.");
        }

        [Fact]
        public async Task Handle_ShouldThrowInvalidOperation_WhenEmailNotConfirmed()
        {
            // Arrange
            var (handler, userManagerMock, _, _, _, configSystemMock, _, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password1!"
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = false;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));

            ex.Message.Should().Be(ErrorMessages.ErrorMessageInvalidEmail);
        }

        [Fact]
        public async Task Handle_ShouldThrowInvalidOperation_WhenUserDeleted()
        {
            // Arrange
            var (handler, userManagerMock, _, _, _, configSystemMock, _, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password1!"
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.DeletedTime = DateTimeOffset.UtcNow;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));

            ex.Message.Should().Be(ErrorMessages.ErrorMessageUserDeleted);
        }

        [Fact]
        public async Task Handle_ShouldActivateUser_WhenUserIsInactive()
        {
            // Arrange
            var (handler, userManagerMock, signInManagerMock, _, _, configSystemMock, unitOfWorkMock, context) = CreateHandler();

            var loginRequest = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password1!"
            };
            var command = new LoginCommand(loginRequest);

            configSystemMock
                .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
                .ReturnsAsync(true);
            configSystemMock
                .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
                .ReturnsAsync(5);
            configSystemMock
                .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
                .ReturnsAsync(5);

            var user = UserFactory.CreateDefault();
            user.Email = loginRequest.Email;
            user.NormalizedEmail = loginRequest.Email.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = false;
            user.LockoutEnabled = true;

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            userManagerMock
                .Setup(x => x.FindByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            signInManagerMock
                .Setup(x => x.PasswordSignInAsync(user, loginRequest.Password, false, It.IsAny<bool>()))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            user.IsActive.Should().BeTrue();
            unitOfWorkMock.VerifyCalled(
                x => x.SaveAsync(),
                Times.Once());
        }
    }
}


