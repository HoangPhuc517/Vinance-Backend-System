namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class GmailFactory
	{
		public static Gmail CreateDefault(Guid userId, string? address = null, bool isActive = true)
		{
			return new GmailBuilder()
				.WithUserId(userId)
				.WithAddress(address ?? $"user{Guid.NewGuid()}@example.com")
				.WithIsActive(isActive)
				.Build();
		}

		public static Gmail CreateInactive(Guid userId, string? address = null)
		{
			return new GmailBuilder()
				.WithUserId(userId)
				.WithAddress(address ?? $"user{Guid.NewGuid()}@example.com")
				.WithIsActive(false)
				.Build();
		}

		public static Gmail CreateWithFullInfo(Guid userId, string address, string fullName, string avatarUrl)
		{
			return new GmailBuilder()
				.WithUserId(userId)
				.WithAddress(address)
				.WithFullName(fullName)
				.WithAvatarUrl(avatarUrl)
				.WithIsActive(true)
				.Build();
		}

		public static Gmail CreateDeleted(Guid userId, string? address = null)
		{
			return new GmailBuilder()
				.WithUserId(userId)
				.WithAddress(address ?? $"user{Guid.NewGuid()}@example.com")
				.WithIsActive(true)
				.WithDeletedTime(DateTimeOffset.UtcNow)
				.Build();
		}

		public static List<Gmail> CreateMany(Guid userId, int count, bool isActive = true)
		{
			var gmails = new List<Gmail>();
			for (int i = 0; i < count; i++)
			{
				gmails.Add(new GmailBuilder()
					.WithUserId(userId)
					.WithAddress($"user{i}@example.com")
					.WithIsActive(isActive)
					.Build());
			}
			return gmails;
		}
	}
}

