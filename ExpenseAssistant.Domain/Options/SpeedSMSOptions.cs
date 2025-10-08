namespace ExpenseAssistant.Domain.Options
{
	public class SpeedSMSOptions
	{
		public const string SectionName = "SpeedSMS";
		public string RootURL { get; set; } = string.Empty;
		public string AccessToken { get; set; } = string.Empty;
		public int Type { get; set; } 
		public string SenderID { get; set; } = string.Empty;
	}
}