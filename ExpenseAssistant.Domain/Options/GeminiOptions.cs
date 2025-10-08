namespace ExpenseAssistant.Domain.Options
{
	public class GeminiOptions
	{
		public const string SectionName = "Gemini";
		public string ApiKey { get; set; } = string.Empty;
		public string ModelId { get; set; } = string.Empty;
		public string Endpoint { get; set; } = string.Empty;
		public string BaseAddress { get; set; } = string.Empty;
	}
}
