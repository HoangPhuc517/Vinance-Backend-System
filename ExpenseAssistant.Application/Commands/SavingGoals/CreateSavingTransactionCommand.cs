using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;

namespace ExpenseAssistant.Application.Commands.SavingGoals
{
	public class CreateSavingTransactionCommand : IRequest<Guid>
	{
		public Guid SavingGoalId { get; set; }
		
		public CreateSavingTransactionRequest Request { get; set; }
		public CreateSavingTransactionCommand(Guid savingGoalId, CreateSavingTransactionRequest request)
		{
			SavingGoalId = savingGoalId;
			Request = request;
		}

	}
}
