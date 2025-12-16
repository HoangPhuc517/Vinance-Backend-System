using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
	public class GmailMessage : BaseEntity
	{
		public string messageId { get; set; }
		public string Subject { get; set; } = null!;
		public string From { get; set; } = string.Empty;
		public string Snippet { get; set; } = string.Empty;
		public DateTimeOffset TransactionDate { get; set; }
		public decimal? Amount { get; set; }
		public string? Note { get; set; }
		public Guid? CategoryId { get; set; }
		public Guid GmailId { get; set; }
		public Gmail Gmail { get; set; } = null!;
	}
}
