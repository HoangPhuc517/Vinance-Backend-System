namespace ExpenseAssistant.Domain.Options
{
	public class MomoOptions
	{
		public const string SectionName = "Momo";
		public string AccessKey { get; set; }
		public string SecretKey { get; set; }
		public string PartnerCode { get; set; }
		public string BaseUrl { get; set; }
		public string RedirectUrl { get; set; } 
		public string IpnUrl { get; set; } 
		public string RequestType { get; set; }
		public bool AutoCapture { get; set; }
		public string Lang { get; set; }
	}
}
