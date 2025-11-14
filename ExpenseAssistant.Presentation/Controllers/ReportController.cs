namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/report")]
    [ApiController]
    public class ReportController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<ReportResponse>>> GetReportsAsync([FromQuery] GetReportRequest request)
        {
            var command = new ReportQuery(request);
            var result = await sender.Send(command);
            return result;
        }
        [HttpPost]
        public async Task<Guid> CreateReportAsync ([FromForm]ReportRequest report)
        {
            var command = new CreateReportCommand(report);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateReportAsync(Guid id, [FromForm] ReportRequest report)
        {
            var command = new UpdateReportCommand(id, report);
            await sender.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteReportAsync(Guid id)
        {
            var command = new DeleteReportCommand(id);
            await sender.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}/attachment")]
        public async Task<ActionResult> DeleteAttachmentReportAsync(Guid id)
        {
            var command = new DeleteAttachmentReportCommand(id);
            await sender.Send(command);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("reply")]
        public async Task<ActionResult> ReplyReporAsync([FromForm]ReplyReportRequest request)
        {
            var command = new ReplyReportCommand(request);
            await sender.Send(command);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("type")]
        public async Task<Guid> CreateReportTypeAsync(ReportTypeRequest reportType)
        {
            var command = new CreateReportTypeCommand(reportType);
            var result = await sender.Send(command);
            return result;
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("type/{id}")]
        public async Task<ActionResult> UpdateReportTypeAsync(Guid id, ReportTypeRequest reportType)
        {
            var command = new UpdateReportTypeCommand(id, reportType);
            await sender.Send(command);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("type/{id}")]
        public async Task<ActionResult> DeleteReportTypeAsync(Guid id)
        {
            var command = new DeleteReportTypeCommand(id);
            await sender.Send(command);
            return NoContent();
        }


        [HttpGet("type")]
        public async Task<ActionResult<BasePaginatedList<ReportTypeResponse>>> DeleteReportTypeAsync([FromQuery] GetReportTypeRequest request)
        {
            var command = new ReportTypeQuery(request);
            var result = await sender.Send(command);
            return result;
        }

    }
}
