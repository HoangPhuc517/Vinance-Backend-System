namespace ExpenseAssistant.Domain.Options
{
	public class WhisperOptions
	{
		public const string SectionName = "Whisper";

		public string ModelPath { get; set; } = string.Empty;
		public string Secret { get; set; } = string.Empty;
		
	}
}
