using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Application.DTOs.Requests.SavingGoals
{
	public class UpdateSavingGoalRequest
	{
		[Range(1, double.MaxValue, ErrorMessage = "Số tiền mục tiêu phải lớn hơn 0.")]
		public decimal? TargetAmount { get; set; }

		[MaxLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
		public string? Note { get; set; }
		public DateTimeOffset? StartDate { get; set; }

		[DateRange(nameof(StartDate))]
		public DateTimeOffset? EndDate { get; set; }

		[EnumDataType(typeof(SavingGoalStatus), ErrorMessage = "Trạng thái phải theo dạng đúng")]
		public SavingGoalStatus? Status { get; set; }
		public Guid? SavingTypeId { get; set; }
	}
}
