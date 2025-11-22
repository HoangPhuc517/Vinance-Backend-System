namespace ExpenseAssistant.Domain.Options
{
	public class SePayOptions
	{
		public const string SectionName = "SePay";

		public string ClientId { get; set; } = string.Empty;
		public string ClientSecret { get; set; } = string.Empty;
		public string RedirectUri { get; set; } = string.Empty;
		public string BaseUrl { get; set; } = string.Empty;
		public string OauthUrl { get; set; } = string.Empty;
		public string CallbackDeepLinkUrl { get; set; } = string.Empty;

		public List<string> Scopes { get; set; } = new();
	}

}
