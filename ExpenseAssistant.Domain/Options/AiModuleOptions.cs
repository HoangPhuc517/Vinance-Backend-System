namespace ExpenseAssistant.Domain.Options
{
    public class AiModuleOptions
    {
        public const string SectionName = "AiModuleSetting";
        public string OCRUrl { get; set; }
        public string VoiceUrl { get; set; }
        public string EmailUrl { get; set; }
        public string ForecastUrl { get; set; }
    }
}
