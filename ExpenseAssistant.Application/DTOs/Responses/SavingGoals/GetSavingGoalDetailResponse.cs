using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Application.DTOs.Responses.SavingGoals
{
	public class GetSavingGoalDetailResponse
	{
		public SavingSumary Sumaries { get; set; }
		public StatisticS Statistic { get; set; }
	}

    public class StatisticS
    {
        public decimal MaxAmount { get; set; }
		public List<ColumnValue> ChartValue { get; set; } = new List<ColumnValue>();
    }

	public class ColumnValue
	{
		public string Label { get; set; }              
		public decimal TotalSavingAmount { get; set; }
	}

    public class SavingSumary
	{
		public Guid Id { get; set; }
		public decimal TargetAmount { get; set; }
		public decimal AmountAvailable { get; set; } = 0;
		public decimal TotalTrans { get; set; }
		public decimal SavingToday { get; set; }
		public string? Note { get; set; }
		public DateTimeOffset StartDate { get; set; }
		public DateTimeOffset EndDate { get; set; }
		public DateTimeOffset? CompleteDate { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public string Status { get; set; } = SavingGoalStatus.Active.ToString();
		public SavingTypeDetail SavingType { get; set; }
	}
}
