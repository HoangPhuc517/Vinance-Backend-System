namespace ExpenseAssistant.Domain.Options
{
	public class MomoOptions
	{
		public const string SectionName = "Momo";
		public string AccessKey { get; set; } = string.Empty;
		public string SecretKey { get; set; } = string.Empty;
		public string PartnerCode { get; set; } = string.Empty;
		public string BaseUrl { get; set; } = string.Empty;
		public string RedirectUrl { get; set; } = string.Empty; 
		public string IpnUrl { get; set; } = string.Empty; 
		public string RequestType { get; set; } = string.Empty;
		public bool AutoCapture { get; set; }
		public string Lang { get; set; } = "vi";
	}
}
