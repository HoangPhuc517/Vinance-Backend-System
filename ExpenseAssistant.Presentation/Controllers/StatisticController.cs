using ExpenseAssistant.Application.DTOs.Requests.Statistics;
using ExpenseAssistant.Application.DTOs.Responses.Statistics;
using ExpenseAssistant.Application.Queries.Statistic.Categories;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/statistic")]
    [ApiController]
    public class StatisticController(ISender sender) : ControllerBase
    {
        [HttpGet("overview")]
        public async Task<ActionResult<OverviewResponse>> GetStatisticOverview([FromQuery] OverviewRequest request)
        {
            var query = new OverviewStatisticQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }
    }
}
