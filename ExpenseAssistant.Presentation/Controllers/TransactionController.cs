using ExpenseAssistant.Presentation.Attributes;
using ExpenseAssistant.Domain.Enums.Feature;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/transaction")]
    [ApiController]

    public class TransactionController(ISender sender, IWhisperService whisperService) : ControllerBase
	{

		[HttpPost("create")]
        public async Task<ActionResult<Guid>> CreateExpense([FromForm] CreateExpenseRequest model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var command = new CreateExpenseCommand(model);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPost("ocr")]
        [RequireFeature(FeatureType.OcrExpense)]
        public async Task<ActionResult<ExpenseOcrResponse>> ExpenseOcr([FromForm] OcrExpenseRequest file)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var command = new OcrExpenseCommand(file.Invoice);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<bool>> UpdateExpense( UpdateExpenseRequest model, Guid id)
        {
            var command = new UpdateExpenseCommand(model, id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPatch("{id}/debt-transaction")]
        public async Task<ActionResult<bool>> UpdateDebtTransaction(Guid id, UpdateDebtTransactionRequest model)
        {
            var command = new UpdateDebtTransactionCommand(id, model);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteExpense(Guid id)
        {
            var command = new DeleteExpenseCommand(id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ActionResult<OverviewTransactionReponse>> GetExpenseList([FromQuery] ExpenseRequest request)
        {
            var query = new ExpenseListQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseDetailResponse>> GetExpenseById(Guid id)
        {
            var query = new ExpenseDetailQuery(id);
            var result = await sender.Send(query);
            return result;
        }

		[HttpPost("transcribe")]
		[Consumes("multipart/form-data")]
		[RequireFeature(FeatureType.VoiceInput)]
		public async Task<IActionResult> SpeechToText(IFormFile audio)
		{
			if (audio == null || audio.Length == 0)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Audio file is required.");
			}

			var responseText = await whisperService.TranscribeAsync(audio);

			return Ok(new { text = responseText });
		}

		[HttpPost("parse-text")]
		[RequireFeature(FeatureType.ChatInput)]
		public async Task<TextToTranResponse> TextToJson([FromForm] TextToJsonRequest request)
		{
			var command = new TextToTransactionCommand(request);

			var result = await sender.Send(command);
			return result;
		}
	}
}
