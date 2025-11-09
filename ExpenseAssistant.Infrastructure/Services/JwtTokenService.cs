
namespace ExpenseAssistant.Infrastructure.Services
{
	public class JwtTokenService : IJwtTokenService
	{
		private readonly JwtOptions _jwtSettings;
		private readonly UserManager<User> _userManager;
		public JwtTokenService(IOptions<JwtOptions> jwtSettings, UserManager<User> userManager)
		{
			_jwtSettings = jwtSettings.Value;
			_userManager = userManager; 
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
				await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");
			}

			int expirationDays = rememberMe 
				? _jwtSettings.RememberMeRefreshTokenExpirationDays 
				: _jwtSettings.RefreshTokenExpirationDays;

			await _userManager.SetAuthenticationTokenAsync(user, "Default", "RefreshToken", refreshToken);
			await _userManager.SetAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime", DateTime.UtcNow.AddDays(expirationDays).ToString("O"));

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
	}
}
