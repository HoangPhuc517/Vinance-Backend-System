namespace ExpenseAssistant.Tests.Testing.Factories
{
	public static class GmailMessageFactory
	{
		public static GmailMessage CreateDefault(Guid gmailId, string? messageId = null, string? subject = null)
		{
			return new GmailMessageBuilder()
				.WithGmailId(gmailId)
				.WithMessageId(messageId ?? $"msg-{Guid.NewGuid()}")
				.WithSubject(subject ?? "Test Subject")
				.Build();
		}

		public static GmailMessage CreateWithAmount(Guid gmailId, decimal amount, Guid? categoryId = null)
		{
			return new GmailMessageBuilder()
				.WithGmailId(gmailId)
				.WithAmount(amount)
				.WithCategoryId(categoryId)
				.Build();
		}

		public static GmailMessage CreateWithCategory(Guid gmailId, Guid categoryId, decimal? amount = null)
		{
			return new GmailMessageBuilder()
				.WithGmailId(gmailId)
				.WithCategoryId(categoryId)
				.WithAmount(amount)
				.Build();
		}

		public static GmailMessage CreateWithDate(Guid gmailId, DateTimeOffset transactionDate)
		{
			return new GmailMessageBuilder()
				.WithGmailId(gmailId)
				.WithTransactionDate(transactionDate)
				.WithCreatedTime(transactionDate)
				.Build();
		}

		public static List<GmailMessage> CreateMany(Guid gmailId, int count, DateTimeOffset? baseDate = null)
		{
			var messages = new List<GmailMessage>();
			var date = baseDate ?? DateTimeOffset.UtcNow;
			for (int i = 0; i < count; i++)
			{
				messages.Add(new GmailMessageBuilder()
					.WithGmailId(gmailId)
					.WithMessageId($"msg-{i}")
					.WithSubject($"Subject {i}")
					.WithTransactionDate(date.AddDays(-i))
					.WithCreatedTime(date.AddDays(-i))
					.Build());
			}
			return messages;
		}
	}
}

