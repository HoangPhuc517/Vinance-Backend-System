using ExpenseAssistant.Application.DTOs.Responses.Auth;
using ExpenseAssistant.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ExpenseAssistant.Application.Handlers.Account
{
    public class OAuthLoginCommandHandler : IRequestHandler<OAuthLoginCommand, AuthenResponse>
	{
		private readonly UserManager<User> _userManager;
		private readonly IJwtTokenService _jwtTokenService;

		public OAuthLoginCommandHandler(UserManager<User> userManager, IJwtTokenService jwtTokenService)
		{
			_userManager = userManager;
			_jwtTokenService = jwtTokenService;
		}

		public async Task<AuthenResponse> Handle(OAuthLoginCommand request, CancellationToken cancellationToken)
		{
			var claims = request.AuthenticateResult.Principal.Identities.First().Claims;
			var providerId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
			var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
			var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
			var picture = claims.FirstOrDefault(c => c.Type == "picture")?.Value;

			User? user = await FindUserByProvider(request.Provider, providerId, email);

			if (user == null)
			{
				user = await CreateNewOAuthUser(request.Provider, providerId, email, name, picture);
			}
			else
			{
				ValidateUserStatus(user);
				await UpdateOAuthUserInfo(user, request.Provider, providerId, picture);
			}


			string jwtToken = await _jwtTokenService.GenerateJwtToken(user);
			string refreshToken = await _jwtTokenService.GenerateRefreshToken(user);
			await _userManager.UpdateAsync(user);

			return new AuthenResponse
			{
				AccessToken = jwtToken,
				RefreshToken = refreshToken,
				Require2FA = false,
				Message = GetSuccessMessage(request.Provider)
			};
		}

		private async Task<User?> FindUserByProvider(OAuthProvider provider, string? providerId, string? email)
		{
			User? user = null;

			if (!string.IsNullOrEmpty(providerId))
			{
				user = provider switch
				{
					OAuthProvider.Facebook => await _userManager.Users.FirstOrDefaultAsync(u => u.FacebookId == providerId),
					OAuthProvider.Google => await _userManager.Users.FirstOrDefaultAsync(u => u.GoogleId == providerId),
					_ => null
				};
			}

			if (user == null && !string.IsNullOrEmpty(email))
			{
				user = await _userManager.FindByEmailAsync(email);
			}

			return user;
		}

		private async Task<User> CreateNewOAuthUser(OAuthProvider provider, string? providerId, string? email, string? name, string? picture)
		{
			var newUser = new User
			{
				Id = Guid.NewGuid(),
				UserName = email ?? $"{provider.ToString().ToLower()}_{providerId}",
				Email = email,
				FullName = name ?? "",
				AvatarUrl = picture,
				EmailConfirmed = true, 
				IsActive = true,
				CreatedTime = DateTime.UtcNow,
				LastUpdatedTime = DateTime.UtcNow,
				AvailablePlan = 0,
			};

			switch (provider)
			{
				case OAuthProvider.Facebook:
					newUser.FacebookId = providerId;
					break;
				case OAuthProvider.Google:
					newUser.GoogleId = providerId;
					break;
			}

			var createResult = await _userManager.CreateAsync(newUser);
			if (!createResult.Succeeded)
			{
				var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
				throw new BaseException(StatusCodes.Status400BadRequest, $"Failed to create {provider} user: {errors}");
			}

			return newUser;
		}

		private async Task UpdateOAuthUserInfo(User user, OAuthProvider provider, string? providerId, string? picture)
		{
			bool needsUpdate = false;

			switch (provider)
			{
				case OAuthProvider.Facebook:
					if (string.IsNullOrEmpty(user.FacebookId) && !string.IsNullOrEmpty(providerId))
					{
						user.FacebookId = providerId;
						needsUpdate = true;
					}
					break;
				case OAuthProvider.Google:
					if (string.IsNullOrEmpty(user.GoogleId) && !string.IsNullOrEmpty(providerId))
					{
						user.GoogleId = providerId;
						needsUpdate = true;
					}
					break;
			}

			if (string.IsNullOrEmpty(user.AvatarUrl) && !string.IsNullOrEmpty(picture))
			{
				user.AvatarUrl = picture;
				needsUpdate = true;
			}

			user.LastUpdatedTime = DateTimeOffset.UtcNow;
			needsUpdate = true;

			if (needsUpdate)
			{
				var updateResult = await _userManager.UpdateAsync(user);
				if (!updateResult.Succeeded)
				{
					var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
					throw new BaseException(StatusCodes.Status400BadRequest, $"Failed to update {provider} user info: {errors}");
				}
			}
		}

		private void ValidateUserStatus(User user)
		{
			if (user.DeletedTime.HasValue)
			{
				throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageUserDeleted);
			}

			if (user.IsActive != true)
			{
				throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageUserIsUnactive);
			}
		}

		private string GetSuccessMessage(OAuthProvider provider)
		{
			return provider switch
			{
				OAuthProvider.Facebook => SuccessMessages.FACEBOOK_LOGIN_SUCCESSFUL,
				OAuthProvider.Google => SuccessMessages.GOOGLE_LOGIN_SUCCESSFUL,
				_ => SuccessMessages.LOGIN_SUCCESSFUL
			};
		}
	}
}
