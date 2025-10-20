using ExpenseAssistant.Application.DTOs.Requests.Expense;
using ExpenseAssistant.Application.DTOs.Responses.Expense;
using ExpenseAssistant.Application.Queries.Expense;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/expense")]
    [ApiController]
    public class ExpenseController(ISender sender) : ControllerBase
    {

        [HttpPost("create")]
        [SwaggerRequestExample(typeof(CreateExpenseRequest), typeof(CreateExpenseExample))]
        public async Task<ActionResult<Guid>> CreateExpense([FromForm] CreateExpenseRequest model)
        {
            var command = new CreateExpenseCommand(model);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<ExpenseDetailResponse>> UpdateExpense( UpdateExpenseRequest model, Guid id)
        {
            var command = new UpdateExpenseCommand(model, id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteExpense(Guid id)
        {
            var command = new DeleteExpenseCommand(id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<ExpenseResponse>>> GetExpenseList([FromQuery] ExpenseRequest request)
        {
            var query = new ExpenseListQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseDetailResponse>> GetExpenseById(Guid id)
        {
            var query = new ExpenseDetailQuery(id);
            var result = await sender.Send(query);
            return result;
        }
    }
}
