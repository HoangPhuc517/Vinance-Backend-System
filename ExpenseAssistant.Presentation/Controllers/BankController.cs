using ExpenseAssistant.Application.DTOs.Responses.Banks;
using ExpenseAssistant.Application.Queries.Banks;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/bank")]
    [ApiController]
    [Authorize]
    public class BankController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<BankResponse>>> GetBanks()
        {
            var query = new BankListQuery();
            var result = await sender.Send(query);
            return Ok(result);
        }
    }
}

