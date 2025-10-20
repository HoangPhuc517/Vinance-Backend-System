using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;

namespace ExpenseAssistant.Application.Commands.SavingGoals
{
	public class CreateSavingGoalCommand : IRequest<Guid>
	{
		public CreateSavingGoalRequest goalRequest { get; set; }

		public CreateSavingGoalCommand(CreateSavingGoalRequest goalRequest)
		{
			this.goalRequest = goalRequest;
		}
	}
}
