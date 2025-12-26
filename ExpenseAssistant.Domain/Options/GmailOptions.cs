namespace ExpenseAssistant.Domain.Options
{
	public class GmailOptions
	{
		public const string SectionName = "Gmail";

		public string ClientId { get; set; } = string.Empty;
		public string ClientSecret { get; set; } = string.Empty;
		public string RedirectUri { get; set; } = string.Empty;
		public string CallbackUrl { get; set; } = string.Empty;
		public string AuthUrl { get; set; } = string.Empty;
		public string TokenUrl { get; set; } = string.Empty;
		public string ProfileUrl { get; set; } = string.Empty;
		public string MessagesUrl { get; set; } = string.Empty;
		public string HistoryUrl { get; set; } = string.Empty;
		public string WatchUrl { get; set; }  = string.Empty;
		public string TopicName { get; set; } = string.Empty;
		public List<string> WatchLabelIds { get; set; } = new();
		public List<string> Scopes { get; set; } = new();
		public int SyncIntervalMinutes { get; set; }
	}
}
