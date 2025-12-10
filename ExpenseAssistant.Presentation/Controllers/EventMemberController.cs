namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/event-member")]
    [ApiController]
    [Authorize]
    public class EventMemberController(ISender sender) : ControllerBase
    {
        [HttpPost("join")]
        public async Task<ActionResult<Guid>> JoinEvent(Guid eventId)
        {
            var command = new JoinEventCommand(eventId);
            var result = await sender.Send(command);
            return result;
        }

        /// <summary>
        /// Lấy danh sách thành viên trong event
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<ListMemberResponse>> GetListMember(Guid id)
        {
            var query = new ListMemberQuery(id);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("{id}/calculate-membershare")]
        public async Task<ActionResult<MemberShareResponse>> CalculateMemberShare(Guid id)
        {
            var query = new CalculateMemberShareQuery(id);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("{id}/group-infor")]
        public async Task<ActionResult<EventGroupInforResponse>> GetEventGroupInfor(Guid id)
        {
            var query = new EventGroupInforQuery(id);
            var result = await sender.Send(query);
            return result;
        }

        [HttpDelete("{id}/out-group")]
        public async Task<ActionResult<bool>> MemberOutGroup(Guid id)
        {
            var command = new OutEventGroupCommand(id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("remove-member")]
        public async Task<ActionResult<bool>> RemoveMember(Guid eventId, Guid memberId)
        {
            var command = new RemoveEventMemberCommand(eventId, memberId);
            var result = await sender.Send(command);
            return result;
        }
    }
}
