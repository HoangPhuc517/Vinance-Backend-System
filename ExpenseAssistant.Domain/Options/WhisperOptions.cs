namespace ExpenseAssistant.Domain.Options
{
	public class WhisperOptions
	{
		public const string SectionName = "Whisper";

		public string ModelPath { get; set; } = string.Empty;
		public string Language { get; set; } = string.Empty;
		public int MaxFileSizeMB { get; set; }
		public string[] AllowedExtensions { get; set; } 
	}
}
