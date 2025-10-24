
using ExpenseAssistant.Application.DTOs.Requests.AI;

namespace ExpenseAssistant.Presentation.Controllers
{
    [ApiController]
	[Route("api/ai")]
	public class AIController : ControllerBase
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly GeminiOptions _geminiOptions;
		private readonly ISender _sender;

		public AIController(IOptions<GeminiOptions> geminiOptions, IHttpClientFactory httpClientFactory, ISender sender)
		{
			_httpClientFactory = httpClientFactory;
			_geminiOptions = geminiOptions.Value;
			_sender = sender;
		}

		[HttpPost("speech-to-text")]
		[Consumes("multipart/form-data")]
		public async Task<string> SpeechToText([FromForm] AudioUploadRequest model)
		{
			if (model.AudioFile == null || model.AudioFile.Length == 0)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Audio file is required.");
			}

			var filePath = Path.Combine(Path.GetTempPath(), model.AudioFile.FileName);
			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await model.AudioFile.CopyToAsync(stream);
			}

			var command = new TranscribeFileCommand(filePath);

			var result = await _sender.Send(command);
			return result;
		}


		[HttpPost("text-to-json")]
		public async Task<string> TextToJson(string promp)
		{

			var command = new SpecificCategoryCommand(promp);

			var result = await _sender.Send(command);
			return result;
		}
	}
}