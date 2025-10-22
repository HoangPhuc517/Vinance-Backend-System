using ExpenseAssistant.Application.Commands.Event;
using ExpenseAssistant.Application.DTOs.Requests.Event;
using ExpenseAssistant.Application.DTOs.Responses.Event;
using ExpenseAssistant.Application.Queries.Event;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/event")]
    [ApiController]
    public class EventController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateEvent(CreateEventRequest request)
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

        [HttpGet("{id}")]
        public async Task<ActionResult<GetEventDetailResponse>> GetEventDetail(Guid id)
        {
            var query = new EventDetailQuery(id);
            var result = await sender.Send(query);
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<GetEventDetailResponse>> UpdateEvent(Guid id, UpdateEventRequest request)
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
        public async Task<ActionResult<GetEventDetailResponse>> CompleteEvent(Guid id)
        {
            var command = new CompleteEventCommand(id);
            var result = await sender.Send(command);
            return result;
        }
    }
}
