namespace ExpenseAssistant.Tests.Application.Account
{
	public class OAuthLoginCommandHandlerTests : BaseTest
	{
		private Mock<UserManager<User>> CreateUserManager()
		{
			var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();
			var identityOptions = new IdentityOptions();
			var optionsAccessor = Options.Create(identityOptions);

			var userManager = new Mock<UserManager<User>>(
				userStoreMock.Object,
				optionsAccessor,
				null!, null!, null!, null!, null!, null!, null!);

			// Setup Users property to return Context.Users for LINQ queries
			userManager.Setup(x => x.Users).Returns(Context.Users);

			return userManager;
		}

		private Mock<RoleManager<IdentityRole<Guid>>> CreateRoleManager()
		{
			var roleStoreMock = MockingHelper.CreateMock<IRoleStore<IdentityRole<Guid>>>();
			var identityOptions = new IdentityOptions();
			var optionsAccessor = Options.Create(identityOptions);

			var roleManager = new Mock<RoleManager<IdentityRole<Guid>>>(
				roleStoreMock.Object,
				Enumerable.Empty<IRoleValidator<IdentityRole<Guid>>>(),
				null!,
				null!,
				null!);

			return roleManager;
		}

		private OAuthLoginCommandHandler CreateHandler(
			Mock<UserManager<User>> userManagerMock, 
			Mock<IJwtTokenService> jwtTokenServiceMock,
			Mock<RoleManager<IdentityRole<Guid>>>? roleManagerMock = null,
			IUnitOfWork? unitOfWork = null)
		{
			roleManagerMock ??= CreateRoleManager();
			unitOfWork ??= UnitOfWork;

			return new OAuthLoginCommandHandler(
				userManagerMock.Object, 
				roleManagerMock.Object,
				jwtTokenServiceMock.Object,
				unitOfWork);
		}

		private AuthenticateResult CreateAuthenticateResult(string? providerId = "provider123", string? email = "test@example.com", string? name = "Test User", string? picture = "https://example.com/pic.jpg")
		{
			var claims = new List<Claim>();

			if (!string.IsNullOrEmpty(providerId))
			{
				claims.Add(new Claim(ClaimTypes.NameIdentifier, providerId));
			}

			if (!string.IsNullOrEmpty(email))
			{
				claims.Add(new Claim(ClaimTypes.Email, email));
			}

			if (!string.IsNullOrEmpty(name))
			{
				claims.Add(new Claim(ClaimTypes.Name, name));
			}

			if (!string.IsNullOrEmpty(picture))
			{
				claims.Add(new Claim("picture", picture));
			}

			var identity = new ClaimsIdentity(claims, "Test");
			var principal = new ClaimsPrincipal(identity);

			return AuthenticateResult.Success(new AuthenticationTicket(principal, "Test"));
		}

		[Fact]
		public async Task Handle_ShouldCreateNewUser_WhenUserNotFound()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var roleManagerMock = CreateRoleManager();

			// Setup subscription và membership cho Basic subscription
			var basicSubscription = new Subscription
			{
				Id = Guid.NewGuid(),
				Name = "Basic",
				Price = 0,
				IsActive = true
			};
			await Context.Subscriptions.AddAsync(basicSubscription);
			await Context.SaveChangesAsync();

			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock, roleManagerMock);

			var authenticateResult = CreateAuthenticateResult("google123", "newuser@example.com", "New User");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Google);

			// Setup Users to return empty queryable (no existing users)
			userManagerMock
				.Setup(x => x.Users)
				.Returns(Context.Users);

			userManagerMock
				.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
				.ReturnsAsync((User?)null);

			userManagerMock
				.Setup(x => x.CreateAsync(It.IsAny<User>()))
				.ReturnsAsync(IdentityResult.Success);

			roleManagerMock
				.Setup(x => x.RoleExistsAsync(It.IsAny<string>()))
				.ReturnsAsync(true);

			userManagerMock
				.Setup(x => x.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>()))
				.ReturnsAsync(IdentityResult.Success);

			jwtTokenServiceMock
				.Setup(x => x.GenerateJwtToken(It.IsAny<User>()))
				.ReturnsAsync("jwt-token");

			jwtTokenServiceMock
				.Setup(x => x.GenerateRefreshToken(It.IsAny<User>(), false))
				.ReturnsAsync("refresh-token");

			userManagerMock
				.Setup(x => x.UpdateAsync(It.IsAny<User>()))
				.ReturnsAsync(IdentityResult.Success);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			result.AccessToken.Should().Be("jwt-token");
			result.RefreshToken.Should().Be("refresh-token");
			result.Require2FA.Should().BeFalse();
			result.Message.Should().Be(SuccessMessages.GOOGLE_LOGIN_SUCCESSFUL);

			userManagerMock.VerifyCalled(
				x => x.CreateAsync(It.IsAny<User>()),
				Times.Once());
		}

		[Fact]
		public async Task Handle_ShouldLoginExistingUser_WhenUserFoundByProviderId()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var user = UserFactory.CreateDefault();
			user.Email = "test@example.com";
			user.GoogleId = "google123";
			user.IsActive = true;
			user.EmailConfirmed = true;

			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var authenticateResult = CreateAuthenticateResult("google123", "test@example.com");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Google);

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
			result.Message.Should().Be(SuccessMessages.GOOGLE_LOGIN_SUCCESSFUL);
		}

		[Fact]
		public async Task Handle_ShouldLoginExistingUser_WhenUserFoundByEmail()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var user = UserFactory.CreateDefault();
			user.Email = "test@example.com";
			user.IsActive = true;
			user.EmailConfirmed = true;

			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var authenticateResult = CreateAuthenticateResult(null, "test@example.com");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Google);

			userManagerMock
				.Setup(x => x.FindByEmailAsync("test@example.com"))
				.ReturnsAsync(user);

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
		}

		[Fact]
		public async Task Handle_ShouldActivateUser_WhenUserIsInactive()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var user = UserFactory.CreateDefault();
			user.Email = "test@example.com";
			user.GoogleId = "google123";
			user.IsActive = false;
			user.EmailConfirmed = true;

			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var authenticateResult = CreateAuthenticateResult("google123", "test@example.com");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Google);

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
			user.IsActive.Should().BeTrue();
			result.AccessToken.Should().Be("jwt-token");
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserIsDeleted()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var user = UserFactory.CreateDefault();
			user.Email = "test@example.com";
			user.GoogleId = "google123";
			user.DeletedTime = DateTimeOffset.UtcNow;
			user.EmailConfirmed = true;

			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var authenticateResult = CreateAuthenticateResult("google123", "test@example.com");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Google);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status403Forbidden);
			ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageUserDeleted);
		}

		[Fact]
		public async Task Handle_ShouldUpdateFacebookId_WhenUserHasNoFacebookId()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var user = UserFactory.CreateDefault();
			user.Email = "test@example.com";
			user.FacebookId = null;
			user.IsActive = true;
			user.EmailConfirmed = true;

			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var authenticateResult = CreateAuthenticateResult("facebook123", "test@example.com");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Facebook);

			userManagerMock
				.Setup(x => x.FindByEmailAsync("test@example.com"))
				.ReturnsAsync(user);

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
			user.FacebookId.Should().Be("facebook123");
			result.Message.Should().Be(SuccessMessages.FACEBOOK_LOGIN_SUCCESSFUL);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenCreateUserFails()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var jwtTokenServiceMock = MockingHelper.CreateMock<IJwtTokenService>();
			var handler = CreateHandler(userManagerMock, jwtTokenServiceMock);

			var authenticateResult = CreateAuthenticateResult("google123", "newuser@example.com");
			var command = new OAuthLoginCommand(authenticateResult, OAuthProvider.Google);

			// Setup Users to return empty queryable (no existing users)
			userManagerMock
				.Setup(x => x.Users)
				.Returns(Context.Users);

			userManagerMock
				.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
				.ReturnsAsync((User?)null);

			var errors = new IdentityError { Description = "Creation failed" };

			userManagerMock
				.Setup(x => x.CreateAsync(It.IsAny<User>()))
				.ReturnsAsync(IdentityResult.Failed(errors));

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
			ex.ErrorMessage.Should().NotBeNull();
			ex.ErrorMessage!.ToString().Should().Contain("Failed to create");
			ex.ErrorMessage!.ToString().Should().Contain("Google");
		}
	}
}

