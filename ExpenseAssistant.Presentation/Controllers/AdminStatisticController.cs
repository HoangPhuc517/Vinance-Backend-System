namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/admin-statistic")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminStatisticController(ISender sender) : ControllerBase
    {
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStatistic(CancellationToken cancellationToken)
        {
            var query = new DashboardStatisticQuery();
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("advertise")]
        public async Task<IActionResult> GetAdvertiseStatistic(CancellationToken cancellationToken)
        {
            var query = new AdvertiseStatisticQuery();
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("blog")]
        public async Task<IActionResult> GetBlogStatistic(CancellationToken cancellationToken)
        {
            var query = new BlogStatisticQuery();
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserStatistic(CancellationToken cancellationToken)
        {
            var query = new UserStatisticQuery();
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetReportStatistic(CancellationToken cancellationToken)
        {
            var query = new ReportStatisticQuery();
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }
    }
}
