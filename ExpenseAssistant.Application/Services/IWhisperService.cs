namespace ExpenseAssistant.Application.Services
{
	public interface IWhisperService
	{
		Task<string> TranscribeAsync(IFormFile audio);
	}
}
