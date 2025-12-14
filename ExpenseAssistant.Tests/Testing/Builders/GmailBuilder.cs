namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class GmailBuilder
	{
		private readonly Gmail _gmail;

		public GmailBuilder()
		{
			_gmail = new Gmail
			{
				Address = $"test{Guid.NewGuid()}@example.com",
				AccessToken = $"token-{Guid.NewGuid()}",
				RefreshToken = $"refresh-{Guid.NewGuid()}",
				FullName = "Test User",
				AvatarUrl = "https://example.com/avatar.jpg",
				IsActive = true,
				TokenExpiry = DateTimeOffset.UtcNow.AddHours(1)
			};
		}

		public GmailBuilder WithId(Guid id)
		{
			_gmail.Id = id;
			return this;
		}

		public GmailBuilder WithUserId(Guid userId)
		{
			_gmail.UserId = userId;
			return this;
		}

		public GmailBuilder WithAddress(string address)
		{
			_gmail.Address = address;
			return this;
		}

		public GmailBuilder WithAccessToken(string accessToken)
		{
			_gmail.AccessToken = accessToken;
			return this;
		}

		public GmailBuilder WithRefreshToken(string refreshToken)
		{
			_gmail.RefreshToken = refreshToken;
			return this;
		}

		public GmailBuilder WithFullName(string? fullName)
		{
			_gmail.FullName = fullName;
			return this;
		}

		public GmailBuilder WithAvatarUrl(string? avatarUrl)
		{
			_gmail.AvatarUrl = avatarUrl;
			return this;
		}

		public GmailBuilder WithIsActive(bool isActive)
		{
			_gmail.IsActive = isActive;
			return this;
		}

		public GmailBuilder WithTokenExpiry(DateTimeOffset? tokenExpiry)
		{
			_gmail.TokenExpiry = tokenExpiry;
			return this;
		}

		public GmailBuilder WithLastHistoryId(string? lastHistoryId)
		{
			_gmail.LastHistoryId = lastHistoryId;
			return this;
		}

		public GmailBuilder WithDeletedTime(DateTimeOffset? deletedTime)
		{
			_gmail.DeletedTime = deletedTime;
			return this;
		}

		public Gmail Build() => _gmail;
	}
}

