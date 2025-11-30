
namespace ExpenseAssistant.Tests.Infrastructure.Services
{
	public class JwtTokenServiceTests : BaseTest
	{
		private JwtTokenService CreateService(
			Mock<UserManager<User>>? userManagerMock = null,
			IOptions<JwtOptions>? jwtOptions = null)
		{
			if (userManagerMock == null)
			{
				var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();
				var identityOptions = new IdentityOptions();
				var optionsAccessor = Options.Create(identityOptions);
				userManagerMock = new Mock<UserManager<User>>(
					userStoreMock.Object,
					optionsAccessor,
					null!, null!, null!, null!, null!, null!, null!);
			}

			if (jwtOptions == null)
			{
				var jwtSettings = new JwtOptions
				{
					ValidIssuer = "TestIssuer",
					ValidAudience = "TestAudience",
					Secret = "ThisIsAVeryLongSecretKeyForTestingPurposesThatIsAtLeast32Characters",
					AccessTokenExpirationMinutes = 15,
					RefreshTokenExpirationDays = 7,
					RememberMeRefreshTokenExpirationDays = 30
				};
				var optionsMock = MockingHelper.CreateMock<IOptions<JwtOptions>>();
				optionsMock.Setup(x => x.Value).Returns(jwtSettings);
				jwtOptions = optionsMock.Object;
			}

			return new JwtTokenService(jwtOptions, userManagerMock.Object, Context);
		}

		[Fact]
		public async Task GenerateJwtToken_ShouldReturnValidToken()
		{
			// Arrange
			var user = UserFactory.CreateDefault();
			user.Email = "test@example.com";
			user.FullName = "Test User";
			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var userManagerMock = CreateUserManagerMock();
			userManagerMock
				.Setup(x => x.GetRolesAsync(It.IsAny<User>()))
				.ReturnsAsync(new List<string> { "User" });

			var service = CreateService(userManagerMock: userManagerMock);

			// Act
			var token = await service.GenerateJwtToken(user);

			// Assert
			Assert.NotNull(token);
			Assert.NotEmpty(token);
		}

		[Fact]
		public async Task GenerateRefreshToken_ShouldReturnToken_WhenRememberMeIsFalse()
		{
			// Arrange
			var user = UserFactory.CreateDefault();
			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var userManagerMock = CreateUserManagerMock();
			userManagerMock
				.Setup(x => x.GetAuthenticationTokenAsync(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync((string?)null);
			userManagerMock
				.Setup(x => x.SetAuthenticationTokenAsync(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync(IdentityResult.Success);

			var service = CreateService(userManagerMock: userManagerMock);

			// Act
			var refreshToken = await service.GenerateRefreshToken(user, rememberMe: false);

			// Assert
			Assert.NotNull(refreshToken);
			Assert.NotEmpty(refreshToken);
		}

		[Fact]
		public async Task GenerateRefreshToken_ShouldReturnToken_WhenRememberMeIsTrue()
		{
			// Arrange
			var user = UserFactory.CreateDefault();
			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var userManagerMock = CreateUserManagerMock();
			userManagerMock
				.Setup(x => x.GetAuthenticationTokenAsync(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync((string?)null);
			userManagerMock
				.Setup(x => x.SetAuthenticationTokenAsync(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync(IdentityResult.Success);

			var service = CreateService(userManagerMock: userManagerMock);

			// Act
			var refreshToken = await service.GenerateRefreshToken(user, rememberMe: true);

			// Assert
			Assert.NotNull(refreshToken);
			Assert.NotEmpty(refreshToken);
		}

		[Fact]
		public async Task RevokeRefreshToken_ShouldRemoveTokens()
		{
			// Arrange
			var user = UserFactory.CreateDefault();
			await Context.Users.AddAsync(user);
			await Context.SaveChangesAsync();

			var userManagerMock = CreateUserManagerMock();
			userManagerMock
				.Setup(x => x.RemoveAuthenticationTokenAsync(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync(IdentityResult.Success);

			var service = CreateService(userManagerMock: userManagerMock);

			// Act
			await service.RevokeRefreshTokenAsync(user);

			// Assert
			userManagerMock.Verify(
				x => x.RemoveAuthenticationTokenAsync(user, "Default", "RefreshToken"),
				Times.Once);
			userManagerMock.Verify(
				x => x.RemoveAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime"),
				Times.Once);
		}

		[Fact]
		public void GetPrincipalFromExpiredToken_ShouldReturnPrincipal_WhenTokenIsValid()
		{
			// Arrange
			var user = UserFactory.CreateDefault();
			var service = CreateService();
			var token = GenerateTestJwtToken(service, user);

			// Act
			var principal = service.GetPrincipalFromExpiredToken(token);

			// Assert
			Assert.NotNull(principal);
			var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier);
			Assert.NotNull(userIdClaim);
			Assert.Equal(user.Id.ToString(), userIdClaim.Value);
		}

		[Fact]
		public void GetPrincipalFromExpiredToken_ShouldThrow_WhenTokenIsInvalid()
		{
			// Arrange
			var service = CreateService();
			var invalidToken = "invalid.token.here";

			// Act & Assert
			// Invalid tokens can throw ArgumentException (for malformed tokens) or SecurityTokenException (for invalid signatures)
			var ex = Assert.ThrowsAny<Exception>(() => service.GetPrincipalFromExpiredToken(invalidToken));
			Assert.True(ex is ArgumentException || ex is SecurityTokenException);
		}

		private string GenerateTestJwtToken(JwtTokenService service, User user)
		{
			// Generate a token synchronously for testing
			var jwtOptions = new JwtOptions
			{
				ValidIssuer = "TestIssuer",
				ValidAudience = "TestAudience",
				Secret = "ThisIsAVeryLongSecretKeyForTestingPurposesThatIsAtLeast32Characters",
				AccessTokenExpirationMinutes = 15
			};

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
				new Claim(ClaimTypes.Name, user.FullName ?? string.Empty)
			};

			var token = new JwtSecurityToken(
				issuer: jwtOptions.ValidIssuer,
				audience: jwtOptions.ValidAudience,
				claims: claims,
				expires: DateTime.UtcNow.AddMinutes(15),
				signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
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
	}
}

