namespace ExpenseAssistant.Domain.Options
{
	public class OAuthOptions
	{
		public const string SectionName = "OAuth";
		public string CallbackDeepLinkUrl { get; set; } = string.Empty;
	}
}

