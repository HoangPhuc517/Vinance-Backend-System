using ExpenseAssistant.Domain.Options;

namespace ExpenseAssistant.Application.Services
{
	public interface IEmailService
	{
		Task<bool> SendWelcomeEmailAsync(string recipientEmail);
		Task<bool> SendPasswordResetEmailAsync(string recipientEmail, string recipientName, string resetToken);
		Task<bool> SendEmailAsync(string recipientEmail, string recipientName, string subject, string body, bool isHtml = true);
	}
}
