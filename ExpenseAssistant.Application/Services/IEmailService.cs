using ExpenseAssistant.Domain.Options;

namespace ExpenseAssistant.Application.Services
{
	public interface IEmailService
	{
		Task SendConfirmEmailAsync(string recipientEmail);
		Task SendEmailAsync(string toEmail, string subject, string message);
		Task SendTemplateEmailAsync(string toEmail, string toName, string templateId, object dynamicData);
    }
}
