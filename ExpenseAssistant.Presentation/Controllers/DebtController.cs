using ExpenseAssistant.Application.Commands.Debt;
using ExpenseAssistant.Application.DTOs.Requests.Debt;
using ExpenseAssistant.Application.DTOs.Responses.Debt;
using ExpenseAssistant.Application.Queries.Debt;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/debt")]
    [ApiController]
    public class DebtController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateDebt([FromBody] CreateDebtRequest createDebtTransactionRequest)
        {
            var command = new CreateDebtCommand(createDebtTransactionRequest);
            var result = await sender.Send(command);
            return result;
        }

        [HttpPost("transaction")]
        public async Task<ActionResult<Guid>> CreateDebtTransaction([FromBody] CreateDebtTransactionRequest createDebtTransactionRequest)
        {
            var command = new CreateDebtTransactionCommand(createDebtTransactionRequest);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ActionResult<GetListDebtResponse>> GetDebts([FromQuery] GetListDebtRequest getListDebtRequest)
        {
            var query = new DebtListQuery(getListDebtRequest);
            var result = await sender.Send(query);
            return result;
        }

        /// <summary>
        /// transactionId = null khi transaction Type Lend hoặc Borrow 
        /// </summary>
        /// <param name="id">Gán debtId</param>
        /// <param name="transactionId">Gán transactionId khi transaction Type DebtCollection || Repay</param>
        /// <returns></returns>
        [HttpGet("detail")]
        public async Task<ActionResult<GetDebtDetailResponse>> GetDebtDetail(Guid id, Guid? transactionId)
        {
            var query = new DebtDetailQuery(id, transactionId);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("transactions/{id}")]
        public async Task<ActionResult<BasePaginatedList<ExpenseListResponse>>> GetDebtTransactions(Guid id, int pageIndex = 1, int pageSize = 10)
        {
            var query = new DebtTransactionListQuery(id, pageIndex, pageSize);
            var result = await sender.Send(query);
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateDebt(Guid id, [FromBody] UpdateDebtRequest updateDebtRequest)
        {
            var command = new UpdateDebtCommand(id, updateDebtRequest);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteDebt(Guid id)
        {
            var command = new DeleteDebtCommand(id);
            var result = await sender.Send(command);
            return result;
        }
    }
}
