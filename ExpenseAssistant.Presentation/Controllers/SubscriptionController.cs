using ExpenseAssistant.Application.DTOs.Requests.Subscription;
using ExpenseAssistant.Application.DTOs.Responses.Subscription;
using ExpenseAssistant.Application.Queries.Subscriptions;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/subscription")]
    [ApiController]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISender _sender;

        public SubscriptionController(ISender sender)
        {
            _sender = sender;
        }

       
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<SubscriptionResponse>>> GetSubscriptions([FromQuery] GetSubscriptionListRequest request)
        {
            var query = new SubscriptionListQuery(request);
            var result = await _sender.Send(query);
            return Ok(result);
        }
    }
}

