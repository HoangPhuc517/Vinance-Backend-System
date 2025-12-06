namespace ExpenseAssistant.Domain.Options
{
    public class OcrModuleOptions
    {
        public const string SectionName = "AiModuleSetting";
        public string OCRUrl { get; set; }
        public string VoiceUrl { get; set; }
    }
}
