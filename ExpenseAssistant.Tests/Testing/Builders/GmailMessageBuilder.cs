namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class GmailMessageBuilder
	{
		private readonly GmailMessage _message;

		public GmailMessageBuilder()
		{
			_message = new GmailMessage
			{
				messageId = $"msg-{Guid.NewGuid()}",
				Subject = "Test Subject",
				From = "test@example.com",
				Snippet = "Test snippet",
				TransactionDate = DateTimeOffset.UtcNow,
				Amount = null,
				Note = null,
				CategoryId = null
			};
		}

		public GmailMessageBuilder WithId(Guid id)
		{
			_message.Id = id;
			return this;
		}

		public GmailMessageBuilder WithMessageId(string messageId)
		{
			_message.messageId = messageId;
			return this;
		}

		public GmailMessageBuilder WithGmailId(Guid gmailId)
		{
			_message.GmailId = gmailId;
			return this;
		}

		public GmailMessageBuilder WithGmail(Gmail gmail)
		{
			_message.GmailId = gmail.Id;
			_message.Gmail = gmail;
			return this;
		}

		public GmailMessageBuilder WithSubject(string subject)
		{
			_message.Subject = subject;
			return this;
		}

		public GmailMessageBuilder WithFrom(string from)
		{
			_message.From = from;
			return this;
		}

		public GmailMessageBuilder WithSnippet(string snippet)
		{
			_message.Snippet = snippet;
			return this;
		}

		public GmailMessageBuilder WithTransactionDate(DateTimeOffset transactionDate)
		{
			_message.TransactionDate = transactionDate;
			return this;
		}

		public GmailMessageBuilder WithAmount(decimal? amount)
		{
			_message.Amount = amount;
			return this;
		}

		public GmailMessageBuilder WithNote(string? note)
		{
			_message.Note = note;
			return this;
		}

		public GmailMessageBuilder WithCategoryId(Guid? categoryId)
		{
			_message.CategoryId = categoryId;
			return this;
		}

		public GmailMessageBuilder WithCreatedTime(DateTimeOffset createdTime)
		{
			_message.CreatedTime = createdTime;
			return this;
		}

		public GmailMessage Build() => _message;
	}
}

