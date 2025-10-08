using ExpenseAssistant.Application.DTOs.Responses;

namespace ExpenseAssistant.Application.Commands.AI
{
	public class TranscribeFileCommand : IRequest<string>
	{
		public string FilePath { get; set; } = string.Empty;

		public TranscribeFileCommand(string filePath)
		{
			FilePath = filePath;
		}
	}
}
