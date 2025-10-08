using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class EmailService : IEmailService
	{
		private readonly MailOptions _mailOptions;
		private readonly ILogger<EmailService> _logger;
		private readonly UserManager<User> _userManager;

		public EmailService(IOptions<MailOptions> mailOptions, ILogger<EmailService> logger, UserManager<User> userManager)
		{
			_mailOptions = mailOptions.Value;
			_logger = logger;
			_userManager = userManager;
		}

		public async Task<bool> SendWelcomeEmailAsync(string recipientEmail)
		{
			var user = await _userManager.FindByEmailAsync(recipientEmail);
			var token = await _userManager.GenerateEmailConfirmationTokenAsync(user!);
			var encodedToken = HttpUtility.UrlEncode(token);
			var encodedEmail = HttpUtility.UrlEncode(recipientEmail);

			var subject = "Chào mừng bạn đến với ViNance!";
			var confirmationLink = $"{_mailOptions.ConfirmLink}?email={encodedEmail}&token={encodedToken}";
			
			var body = $@"
				<html>
				<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
					<div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
						<h2 style='color: #2c3e50; text-align: center;'>Chào mừng đến với ViNance!</h2>
						
						<p>Xin chào <strong>{user.FullName}</strong>,</p>
						
						<p>Cảm ơn bạn đã đăng ký tài khoản tại ViNance. Chúng tôi rất vui được chào đón bạn!</p>
						
						<p>Để hoàn tất quá trình đăng ký và kích hoạt tài khoản của bạn, vui lòng nhấp vào liên kết bên dưới:</p>
						
						<div style='text-align: center; margin: 30px 0;'>
							<a href='{confirmationLink}' 
							   style='background-color: #3498db; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; display: inline-block;'>
								Xác thực Email
							</a>
						</div>
						
						<p>Nếu nút trên không hoạt động, bạn có thể sao chép và dán liên kết sau vào trình duyệt:</p>
						<p style='word-break: break-all; background-color: #f8f9fa; padding: 10px; border-radius: 3px;'>
							{confirmationLink}
						</p>
						
						<p><strong>Lưu ý:</strong> Liên kết này sẽ hết hạn sau 24 giờ.</p>
						
						<p>Nếu bạn không tạo tài khoản này, vui lòng bỏ qua email này.</p>
						
						<hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
						
						<p style='font-size: 12px; color: #666; text-align: center;'>
							Email này được gửi tự động từ hệ thống ViNance.<br>
							Vui lòng không trả lời email này.
						</p>
					</div>
				</body>
				</html>";

			return await SendEmailAsync(recipientEmail, user.FullName, subject, body, true);
		}

		public async Task<bool> SendPasswordResetEmailAsync(string recipientEmail, string recipientName, string resetToken)
		{
			var subject = "Đặt lại mật khẩu - ViNance";
			var resetLink = $"{_mailOptions.ResetPasswordLink}?token={resetToken}&email={recipientEmail}";
			
			var body = $@"
				<html>
				<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
					<div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
						<h2 style='color: #2c3e50; text-align: center;'>Đặt lại mật khẩu</h2>
						
						<p>Xin chào <strong>{recipientName}</strong>,</p>
						
						<p>Bạn đã yêu cầu đặt lại mật khẩu cho tài khoản ViNance của mình.</p>
						
						<p>Vui lòng nhấp vào liên kết bên dưới để đặt lại mật khẩu:</p>
						
						<div style='text-align: center; margin: 30px 0;'>
							<a href='{resetLink}' 
							   style='background-color: #e74c3c; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; display: inline-block;'>
								Đặt lại mật khẩu
							</a>
						</div>
						
						<p>Nếu nút trên không hoạt động, bạn có thể sao chép và dán liên kết sau vào trình duyệt:</p>
						<p style='word-break: break-all; background-color: #f8f9fa; padding: 10px; border-radius: 3px;'>
							{resetLink}
						</p>
						
						<p><strong>Lưu ý:</strong> Liên kết này sẽ hết hạn sau 1 giờ.</p>
						
						<p>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này và mật khẩu của bạn sẽ không thay đổi.</p>
						
						<hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
						
						<p style='font-size: 12px; color: #666; text-align: center;'>
							Email này được gửi tự động từ hệ thống ViNance.<br>
							Vui lòng không trả lời email này.
						</p>
					</div>
				</body>
				</html>";

			return await SendEmailAsync(recipientEmail, recipientName, subject, body, true);
		}

		public async Task<bool> SendEmailAsync(string recipientEmail, string recipientName, string subject, string body, bool isHtml = true)
		{
			
				using var smtpClient = new SmtpClient(_mailOptions.SmtpServer, _mailOptions.Port);
				smtpClient.EnableSsl = true;
				smtpClient.Credentials = new NetworkCredential(_mailOptions.Username, _mailOptions.Password);

				using var mailMessage = new MailMessage();
				mailMessage.From = new MailAddress(_mailOptions.SenderEmail, _mailOptions.SenderName);
				mailMessage.To.Add(new MailAddress(recipientEmail, recipientName));
				mailMessage.Subject = subject;
				mailMessage.Body = body;
				mailMessage.IsBodyHtml = isHtml;

				await smtpClient.SendMailAsync(mailMessage);

				_logger.LogInformation("Email sent successfully to {RecipientEmail} with subject: {Subject}", 
					recipientEmail, subject);

				return true;
			
		}
	}
}
