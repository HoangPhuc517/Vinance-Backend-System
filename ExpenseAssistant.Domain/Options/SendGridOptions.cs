namespace ExpenseAssistant.Domain.Options
{
    public class SendGridOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string ConfirmLink { get; set; } = string.Empty;
    }
}
