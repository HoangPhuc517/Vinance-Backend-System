namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/periodic-transaction")]
    [ApiController]
    public class PeriodicTransactionController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<PeriodicTransactionResponse>>> GetPaggingPeriodicAsync([FromQuery] GetPeriodicTransactionRequest queryParameters)
        {
            var query = new PeriodicTransactionQuery(queryParameters);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PeriodicTransactionResponse>> GetPeriodicByIdAsync(Guid id)
        {
            var query = new PeriodicTransactionDetailQuery(id);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePeriodicTransaction(PeriodicTransactionRequest periodicTransactionRequest)
        {
            var command = new CreatePeriodicTransactionCommand(periodicTransactionRequest);
            await sender.Send(command);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePeriodicTransaction(Guid id, UpdatePeriodicRequest periodicTransactionRequest)
        {
            var command = new UpdatePeriodicTransactionCommand(id, periodicTransactionRequest);
            await sender.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePeriodicTransaction(Guid id)
        {
            var command = new DeletePeriodicTransactionCommand(id);
            await sender.Send(command);
            return NoContent();
        }
    }
}
