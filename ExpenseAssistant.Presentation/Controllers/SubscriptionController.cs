using ExpenseAssistant.Application.DTOs.Requests.Subscription;
using ExpenseAssistant.Application.DTOs.Responses.MemberShip;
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
        private readonly IFeaturePermissionUtil _featurePermissionUtil;
        private readonly IUserContextService _userContextService;

        public SubscriptionController(
            ISender sender,
            IFeaturePermissionUtil featurePermissionUtil,
            IUserContextService userContextService)
        {
            _sender = sender;
            _featurePermissionUtil = featurePermissionUtil;
            _userContextService = userContextService;
        }

       
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<SubscriptionResponse>>> GetSubscriptions([FromQuery] GetSubscriptionListRequest request)
        {
            var query = new SubscriptionListQuery(request);
            var result = await _sender.Send(query);
            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<ActionResult<MembershipFeatureInfo>> GetMyMembership()
        {
            var userId = _userContextService.GetUserId();
            if (userId == null)
            {
                return Unauthorized(new { code = StatusCodes.Status401Unauthorized, message = "Unauthorized" });
            }

            var membershipInfo = await _featurePermissionUtil.GetUserMembershipInfoAsync(userId.Value);
            if (membershipInfo == null)
            {
                return NotFound(new { code = StatusCodes.Status404NotFound, message = "Không tìm thấy thông tin membership" });
            }

            return Ok(membershipInfo);
        }

        [HttpGet("{id}/membership-history")]
        public async Task<ActionResult<SubscriptionMembershipHistoryResponse>> GetSubscriptionMembershipHistory(Guid id)
        {
          
                var query = new GetSubscriptionMembershipHistoryQuery(id);
                var result = await _sender.Send(query);
                return Ok(result);
        }
    }
}

