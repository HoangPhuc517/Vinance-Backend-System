using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;

namespace ExpenseAssistant.Application.Commands.SavingGoals
{
	public class UpdateSavingGoalCommand : IRequest<Unit>
	{
		public Guid Id { get; set; }
		public UpdateSavingGoalRequest UpdateSaving { get; set; }

		public UpdateSavingGoalCommand(Guid guid ,UpdateSavingGoalRequest updateSaving)
		{
			Id = guid;
			UpdateSaving = updateSaving;
		}

	}
}
