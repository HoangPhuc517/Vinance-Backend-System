namespace ExpenseAssistant.Domain.Options
{
    public class SendGridOptions
    {
        public const string SectionName = "SendGrid";
        public string ApiKey { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string ConfirmLink { get; set; } = string.Empty;
        public string ConfirmTemplate { get; set; } = string.Empty;
        public string ConfirmSuccessReturn { get; set; } = string.Empty;
        public string ConfirmFailReturn { get; set; } = string.Empty;
    }
}
