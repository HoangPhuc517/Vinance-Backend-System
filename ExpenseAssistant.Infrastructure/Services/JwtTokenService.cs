
using ExpenseAssistant.Application.DTOs.Responses.Auth;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class JwtTokenService : IJwtTokenService
	{
		private readonly JwtOptions _jwtSettings;
		private readonly UserManager<User> _userManager;
		private readonly DatabaseContext _dbContext;

		public JwtTokenService(IOptions<JwtOptions> jwtSettings, UserManager<User> userManager, DatabaseContext dbContext)
		{
			_jwtSettings = jwtSettings.Value;
			_userManager = userManager;
			_dbContext = dbContext;
		}
		public async Task<string> GenerateJwtToken(User user)
		{
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
				new Claim(ClaimTypes.Name, user.FullName ?? string.Empty),
				new Claim("avatar", user.AvatarUrl ?? string.Empty),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

			};
			var roles = _userManager.GetRolesAsync(user).Result;
			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			var token = new JwtSecurityToken(
						issuer: _jwtSettings.ValidIssuer,
						audience: _jwtSettings.ValidAudience,
						claims: claims,
						expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
						signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}

		public async Task<string> GenerateRefreshToken(User user, bool rememberMe = false)
		{
			var randomNumber = new byte[64];
			using var rng = RandomNumberGenerator.Create();
			rng.GetBytes(randomNumber);
			string refreshToken = Convert.ToBase64String(randomNumber);

			string? initToken = await _userManager.GetAuthenticationTokenAsync(user, "Default", "RefreshToken");
			if (initToken != null)
			{
				await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshToken");
			}

			var existingExpiryTimeString = await _userManager.GetAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");
			var isNewToken = string.IsNullOrEmpty(existingExpiryTimeString);

			if (isNewToken)
			{
				int expirationDays = rememberMe 
					? _jwtSettings.RememberMeRefreshTokenExpirationDays 
					: _jwtSettings.RefreshTokenExpirationDays;

				var expiryTime = DateTime.UtcNow.AddDays(expirationDays);
				await _userManager.SetAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime", expiryTime.ToString("O"));
			}

			await _userManager.SetAuthenticationTokenAsync(user, "Default", "RefreshToken", refreshToken);

			return refreshToken;
		}

		public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
		{
			var tokenValidationParameters = new TokenValidationParameters
			{
				ValidateAudience = false,
				ValidateIssuer = false,
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret!)),
				ValidateLifetime = false
			};

			var tokenHandler = new JwtSecurityTokenHandler();
			var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

			if (securityToken is not JwtSecurityToken jwtSecurityToken ||
				!jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
			{
				throw new SecurityTokenException("Invalid token");
			}

			return principal;
		}

		public async Task<AuthenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(refreshToken))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageTokenRequired);
			}

			var userToken = await _dbContext.Set<IdentityUserToken<Guid>>()
				.FirstOrDefaultAsync(
					ut => ut.LoginProvider == "Default" 
						&& ut.Name == "RefreshToken" 
						&& ut.Value == refreshToken,
					cancellationToken);

			if (userToken == null)
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageInvalidRefreshToken);
			}

			var user = await _userManager.FindByIdAsync(userToken.UserId.ToString());
			if (user == null)
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageInvalidRefreshToken);
			}

			if (user.DeletedTime.HasValue)
			{
				throw new InvalidOperationException(ErrorMessages.ErrorMessageUserDeleted);
			}

			var expiryTimeString = await _userManager.GetAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");
			if (string.IsNullOrEmpty(expiryTimeString))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageInvalidRefreshToken);
			}

			if (DateTime.TryParse(expiryTimeString, out var expiryTime))
			{
				if (DateTime.UtcNow > expiryTime)
				{
					await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshToken");
					await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");
					throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageExpiredRefreshToken);
				}
			}


            string newAccessToken = await GenerateJwtToken(user);
			string newRefreshToken = await GenerateRefreshToken(user);
			await _userManager.UpdateAsync(user);
			user.LastAccessTime = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new AuthenResponse
			{
				AccessToken = newAccessToken,
				RefreshToken = newRefreshToken,
				Require2FA = false,
				Message = SuccessMessages.SUCCESS
			};
		}

		public async Task RevokeRefreshTokenAsync(User user)
		{
			await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshToken");
			await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");
		}
	}
}
