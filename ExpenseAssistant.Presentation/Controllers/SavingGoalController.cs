using ExpenseAssistant.Application.Commands.SavingGoals;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.DTOs.Responses.SavingGoals;
using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Domain.Enums.SavingType;
using ExpenseAssistant.Presentation.Attributes;
using ExpenseAssistant.Domain.Enums.Feature;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/savinggoal")]
	[ApiController]
	[Authorize]
	public class SavingGoalController(ISender sender) : ControllerBase
	{

		[HttpGet("me")]
		public async Task<ActionResult<BasePaginatedList<GetOwnSavingGoalResponse>>> GetSavingGoals([FromQuery] GetOwnSavingGoalRequest filter)
		{
			var query = new GetOwnSavingGoalQuery(filter);
			var result = await sender.Send(query);
			return result;
		}

		[HttpGet("types")]
		public async Task<ActionResult<IEnumerable<SavingTypeResponse>>> GetSavingTypes([FromQuery] SavingTypeStatus? status)
		{
			var query = new GetSavingTypesQuery(status);
			var result = await sender.Send(query);
			return result;
		}

		[HttpGet("{id:guid}")]
		public async Task<ActionResult<GetSavingGoalDetailResponse>> GetSavingGoalById([FromRoute] Guid id)
		{
			var query = new GetSavingGoalDetailQuery(id);
			var result = await sender.Send(query);
			return result;
		}

		[HttpGet("{id:guid}/transaction")]
		public async Task<ActionResult<BasePaginatedList<GetSavingTransactionsResponse>>> GetSavingGoalTransactions([FromRoute] Guid id, [FromQuery] GetSavingTransactionsRequest filter)
		{
			var query = new GetSavingTransactionsQuery(id, filter);
			var result = await sender.Send(query);
			return result;
		}

		[HttpPost("{id:guid}/transaction")]
		public async Task<ActionResult<Guid>> CreateSavingGoalTransaction([FromRoute] Guid id, [FromQuery] CreateSavingTransactionRequest request)
		{
			var query = new CreateSavingTransactionCommand(id, request);
			var result = await sender.Send(query);
			return result;
		}

		[HttpPost]
		[RequireFeature(FeatureType.SavingsGoalLimit)]
		public async Task<ActionResult<Guid>> CreateSavingGoal([FromBody] CreateSavingGoalRequest request)
		{
			var command = new CreateSavingGoalCommand(request);
			var result = await sender.Send(command);
			return result;
		}

		[HttpPut("{id:guid}")]
		public async Task<ActionResult> UpdateSavingGoal(Guid id, [FromBody] UpdateSavingGoalRequest request)
		{
			var command = new UpdateSavingGoalCommand(id, request);
			await sender.Send(command);
			return NoContent();
		}

	
	}
}
