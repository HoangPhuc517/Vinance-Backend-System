using ExpenseAssistant.Presentation.Attributes;
using ExpenseAssistant.Domain.Enums.Feature;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/budget")]
    [ApiController]
    [Authorize]
    public class BudgetController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// isReplace: true - ghì đè ngân sách cùng daterange và category ; false - tạo mới và báo lỗi nếu trùng
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isReplace"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireFeature(FeatureType.BudgetLimit)]
        public async Task<ActionResult<Guid>> CreateBudgtet(BudgetRequest request, bool isReplace)
        {
            var command = new CreateBudgetCommand(request, isReplace);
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
        public async Task<ActionResult<bool>> UpdateBudget(Guid id, BudgetRequest request)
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
