
using ExpenseAssistant.Application.DTOs.Commons;

namespace ExpenseAssistant.Application.Queries.SavingGoals
{
	public class GetOwnSavingGoalQuery : IRequest<BasePaginatedList<GetOwnSavingGoalResponse>>
	{
		public GetOwnSavingGoalRequest Filter { get; set; }

		public GetOwnSavingGoalQuery(GetOwnSavingGoalRequest filter)
		{
			Filter = filter;
		}
	}
}
