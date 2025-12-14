namespace ExpenseAssistant.Infrastructure.Services
{
	public class EmailService : IEmailService
	{
		private readonly ILogger<EmailService> _logger;
		private readonly UserManager<User> _userManager;
        private readonly SendGridOptions _sendGridOptions;

        public EmailService(ILogger<EmailService> logger, UserManager<User> userManager, IOptions<SendGridOptions> sendGridOptions)
		{
			_logger = logger;
			_userManager = userManager;
			_sendGridOptions = sendGridOptions.Value;
		}

        public async Task SendConfirmEmailAsync(string recipientEmail)
        {
            var user = await _userManager.FindByEmailAsync(recipientEmail);
            if (user == null) return;

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = HttpUtility.UrlEncode(token);
            var encodedEmail = HttpUtility.UrlEncode(recipientEmail);

            var confirmationLink = $"{_sendGridOptions.ConfirmLink}?email={encodedEmail}&token={encodedToken}";

            var client = new SendGridClient(_sendGridOptions.ApiKey);

            var from = new EmailAddress(_sendGridOptions.SenderEmail, _sendGridOptions.SenderName);
            var to = new EmailAddress(user.Email, user.FullName);

            var msg = new SendGridMessage
            {
                From = from,
                TemplateId = "d-afc2ddb8d35048c0917c18f836d9c409"
            };

            msg.AddTo(to);
            msg.SetTemplateData(new
            {
                username = user.FullName,
                button_url = confirmationLink,
            });

            try
            {
                await client.SendEmailAsync(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fail when send email to user {GmailMessage}", ex.Message);
            }
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var client = new SendGridClient(_sendGridOptions.ApiKey);
            var from = new EmailAddress(_sendGridOptions.SenderEmail, _sendGridOptions.SenderName);
            var to = new EmailAddress(toEmail);
            var msg = MailHelper.CreateSingleEmail(from, to, subject, message, message);

            try
            {
                await client.SendEmailAsync(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fail when send email to user {GmailMessage}", ex.Message);
            }
        }

        public async Task SendTemplateEmailAsync(string toEmail, string toName, string templateId, object dynamicData)
        {
            var client = new SendGridClient(_sendGridOptions.ApiKey);
            var from = new EmailAddress(_sendGridOptions.SenderEmail, _sendGridOptions.SenderName);
            var to = new EmailAddress(toEmail, toName);

            var msg = MailHelper.CreateSingleTemplateEmail(from, to, templateId, dynamicData);

            try
            {
                await client.SendEmailAsync(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fail when send email to user {GmailMessage}", ex.Message);
            }
        }
    }
}
