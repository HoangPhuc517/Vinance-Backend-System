using ExpenseAssistant.Application.DTOs.Responses.SavingGoals;

namespace ExpenseAssistant.Application.Queries.SavingGoals
{
	public class GetSavingGoalDetailQuery : IRequest<GetSavingGoalDetailResponse>
	{
		public Guid Id { get; set; }
		public GetSavingGoalDetailQuery(Guid id)
		{
			Id = id;
		}
	}
}
