namespace ExpenseAssistant.Domain.Options
{
	public class CloudinaryOptions
	{
		public string CloudName { get; set; }
		public string ApiKey { get; set; }
		public string ApiSecret { get; set; }

		public const string SectionName = "CloudinarySettings";
	}
}
