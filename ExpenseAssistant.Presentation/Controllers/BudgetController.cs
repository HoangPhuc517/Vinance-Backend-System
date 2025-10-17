using ExpenseAssistant.Application.Commands.Budget;
using ExpenseAssistant.Application.DTOs.Requests.Budget;
using ExpenseAssistant.Application.DTOs.Responses.Budget;
using ExpenseAssistant.Application.Queries.Budget;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/budget")]
    [ApiController]
    [Authorize]
    public class BudgetController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateBudgtet(CreateBudgetRequest request)
        {
            var command = new CreateBudgetCommand(request, false);
            Guid result = await sender.Send(command);
            return result;
        }

        /// <summary>
        /// Nếu người dùng chọn ghì đè ngân sách thì call API này
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("comfirm")]
        public async Task<ActionResult<Guid>> ReplaceBudgtet(CreateBudgetRequest request)
        {
            var command = new CreateBudgetCommand(request, true);
            Guid result = await sender.Send(command);
            return result;
        }

        [HttpGet("date_range")]
        public async Task<ActionResult<List<GetBudgetDateRangeResponse>>> GetListDateRange()
        {
            var query = new BudgetDateRangeListQuery();
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet]
        public async Task<ActionResult<GetListBudgetResponse>> FilterBudget([FromQuery] GetListBudgetRequest request)
        {
            var query = new BudgetListQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetBudgetDetailResponse>> GetBudgetDetail(Guid id)
        {
            var query = new BudgetDetailQuery(id);
            var result = await sender.Send(query);
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<GetBudgetDetailResponse>> UpdateBudget(Guid id, UpdateBudgetRequest request)
        {
            var command = new UpdateBudgetCommand(id, request);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBudget(Guid id)
        {
            var command = new DeleteBudgetCommand(id);
            var result = await sender.Send(command);
            return result;
        }
    }
}
