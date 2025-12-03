using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Application.DTOs.Responses.SavingGoals
{
	public class GetOwnSavingGoalResponse 
	{
		public Guid Id { get; set; }
		public decimal TargetAmount { get; set; }
		public decimal AmountAvailable { get; set; } = 0;
		public string? Note { get; set; }
		public DateTimeOffset StartDate { get; set; }
		public DateTimeOffset EndDate { get; set; }
		public DateTimeOffset? CompleteDate { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public string Status { get; set; } = SavingGoalStatus.Active.ToString();
		public SavingTypeDetail SavingType { get; set; }
	}

	public class SavingTypeDetail
	{
		public Guid Id { get; set; }
		public string Name { get; set; } 
		public string? Icon { get; set; }
	}

}
