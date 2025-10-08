namespace ExpenseAssistant.Application.Services
{
	public interface ISMSService
	{
		Task<bool> SendSMSAsync(string phoneNumber, string message);
		Task<string> SendTwoFactorCodeAsync(string phoneNumber, string code);
	}
}
