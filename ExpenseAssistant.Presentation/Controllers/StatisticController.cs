namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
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

        [HttpGet("transaction-state")]
        public async Task<ActionResult<TransactionStateResponse>> GetTransactionStateStatistic([FromQuery] TransactionStateRequest request)
        {
            var query = new TransactionStateStatisticQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("transaction-category")]
        public async Task<ActionResult<TransactionCategoryStatisticResponse>> GetTransactionCategoryStatistic([FromQuery] TransactionCategoryStatisticRequest request)
        {
            var query = new TransactionCategoryStatisticQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("home")]
        public async Task<ActionResult<HomeStatisticResponse>> GetHomeStatistic()
        {
            var query = new HomeStatisticQuery();
            var result = await sender.Send(query);
            return Ok(result);
        }

    }
}
