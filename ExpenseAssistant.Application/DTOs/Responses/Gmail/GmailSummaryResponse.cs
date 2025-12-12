namespace ExpenseAssistant.Application.DTOs.Responses.Gmail
{
	public class GmailSummaryResponse
	{
		public Guid Id { get; set; }
		public string Address { get; set; } = string.Empty;
		public string? FullName { get; set; }
		public string? AvatarUrl { get; set; }
		public bool IsActive { get; set; }
	}
}

