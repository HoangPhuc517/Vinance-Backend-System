using ExpenseAssistant.Application.Commands.AI;

namespace ExpenseAssistant.Application.Handlers.AI
{
	public class TranscribeFileHandler : IRequestHandler<TranscribeFileCommand, string>
	{
		private readonly IWhisperService _whisperService;

		public TranscribeFileHandler(IWhisperService whisperService)
		{
			_whisperService = whisperService;
		}

		public async Task<string> Handle(TranscribeFileCommand request, CancellationToken cancellationToken)
		{
				var transcription = await _whisperService.TranscribeAsync(request.FilePath);

				return transcription;
		}
	}
}
