using ExpenseAssistant.Application.Commands.ReportTypes;
using ExpenseAssistant.Application.DTOs.Requests.ReportTypes;
using ExpenseAssistant.Application.DTOs.Responses.ReportTypes;
using ExpenseAssistant.Application.Queries.ReportTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/report")]
    [ApiController]
    public class ReportController(ISender sender) : ControllerBase
    {
        [HttpPost("type")]
        public async Task<Guid> CreateReportTypeAsync(ReportTypeRequest reportType)
        {
            var command = new CreateReportTypeCommand(reportType);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPut("type")]
        public async Task<ActionResult> UpdateReportTypeAsync(Guid id, ReportTypeRequest reportType)
        {
            var command = new UpdateReportTypeCommand(id, reportType);
            await sender.Send(command);
            return NoContent();
        }

        [HttpDelete("type")]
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
