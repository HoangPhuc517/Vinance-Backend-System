using ExpenseAssistant.Application.DTOs.Requests.AI;

namespace ExpenseAssistant.Presentation.Controllers
{
	[ApiController]
	[Route("api/ai")]
	public class AIController(ISender sender, IWhisperService whisperService) : ControllerBase
	{
		[HttpPost("voice-to-text")]
		[Consumes("multipart/form-data")]
		public async Task<IActionResult> SpeechToText(IFormFile audio)
		{
			if (audio == null || audio.Length == 0)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Audio file is required.");
			}

			var responseText = await whisperService.TranscribeAsync(audio);
			
			return Ok(new { text = responseText });
		}

		[HttpPost("text-to-json")]
		public async Task<string> TextToJson([FromForm] TextToJsonRequest request)
		{
			var command = new TextToTransactionCommand(request);

			var result = await sender.Send(command);
			return result;
		}

	}

}