namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailMessageListItemResponse
	{
		public string Subject { get; set; } = string.Empty;
		public string From { get; set; } = string.Empty;
		public DateTimeOffset TransactionDate { get; set; }
		public string MessageId { get; set; } = string.Empty;
		public decimal? Amount { get; set; }
		public string? Note { get; set; }
		public GmailMessageCategoryResponse? Category { get; set; }
	}

	public class GmailMessageCategoryResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Icon { get; set; }
		public string Type { get; set; } = string.Empty;
	}
}

