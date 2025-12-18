namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/event")]
    [ApiController]
    [Authorize]
    public class EventController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateEvent(EventRequest request)
        {
            var command = new CreateEventCommand(request);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<GetEventResponse>>> GetEventList([FromQuery] GetEventListRequest request)
        {
            var query = new EventListQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("transaction-date")]
        public async Task<ActionResult<List<GetEventResponse>>> GetEventByTransactionDate([FromQuery] string transactionDate)
        {
            var query = new EventActiveByDateQuery(transactionDate);
            var result = await sender.Send(query);
            return result;
        }

        /// <summary>
        /// Nếu event là nhóm thì FullName và AvatarUrl sẽ có dữ liệu cho người tạo Transaction
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<GetEventDetailResponse>> GetEventDetail(Guid id, int pageIndex = 1, int pageSize = 10)
        {
            var query = new EventDetailQuery(id, pageIndex, pageSize);
            var result = await sender.Send(query);
            return result;
        }

        /// <summary>
        /// isDelete: true - người dùng đồng ý xóa các giao dịch nằm ngoài thời gian mới; false - chỉ cập nhật thông tin sự kiện
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="isDelete"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateEvent(Guid id, EventRequest request)
        {
            var command = new UpdateEventCommand(id, request);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteEvent(Guid id)
        {
            var command = new DeleteEventCommand(id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPatch("complete-event")]
        public async Task<ActionResult<bool>> CompleteEvent(Guid id)
        {
            var command = new CompleteEventCommand(id);
            var result = await sender.Send(command);
            return result;
        }
    }
}
