using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
	public class Gmail : BaseEntity
	{
		public string Address { get; set; }
		public string? FullName { get; set; }
		public string? AvatarUrl { get; set; }
		public string AccessToken { get; set; } 
		public string RefreshToken { get; set; }
		public DateTimeOffset? TokenExpiry { get; set; }
		public string? LastHistoryId { get; set; }
		public bool IsActive { get; set; } = true;
		public Guid UserId { get; set; }
		public User User { get; set; }
		public ICollection<GmailMessage> GmailMessages { get; set; } = new List<GmailMessage>();
	}
}
