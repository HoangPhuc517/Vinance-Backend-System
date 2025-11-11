using ExpenseAssistant.Application.Commands.Advertise;
using ExpenseAssistant.Application.DTOs.Requests.Advertise;
using ExpenseAssistant.Application.Queries.Advertise;
using ExpenseAssistant.Domain.Enums.Account;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/advertise")]
    [ApiController]
    public class AdvertiseController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetAdvertiseList([FromQuery] FilterAdvertiseRequest filterAdvertiseRequest, CancellationToken cancellationToken)
        {
            var query = new AdvertiseListQuery(filterAdvertiseRequest);
            var result =  await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("show-ads")]
        public async Task<ActionResult> ShowAdsForUser(CancellationToken cancellationToken)
        {
            var query = new ShowAdsForUserQuery();
            var result = await sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateAdvertise([FromForm] CreateAdvertiseRequest advertiseRequest,  CancellationToken cancellationToken)
        {
            var command = new CreateAdvertiseCommand(advertiseRequest);
            var result = await sender.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateAdvertise(Guid id, [FromForm] UpdateAdvertiseRequest advertiseRequest, CancellationToken cancellationToken)
        {
            var command = new UpdateAdvertiseCommand(id, advertiseRequest);
            var result = await sender.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteAdvertise(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteAdvertiseCommand(id);
            var result = await sender.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpPatch("change-status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ChangeStatusAdvertise(ChangeStatusAdvertiseRequest request, CancellationToken cancellationToken)
        {
            var command = new ChangeStatusAdvertiseCommand(request);
            var result = await sender.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpPatch("click-count")]
        public async Task<ActionResult> IncrementClickCount([FromQuery] Guid id, CancellationToken cancellationToken)
        {
            var command = new UserClickLinkCommand(id);
            var result = await sender.Send(command, cancellationToken);
            return Redirect(result);
        }
    }
}
