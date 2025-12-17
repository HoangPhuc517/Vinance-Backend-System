namespace ExpenseAssistant.Application.DTOs.Requests.SavingGoals
{
	public class CreateSavingGoalRequest
	{
		[Required(ErrorMessage = "Số tiền mục tiêu là bắt buộc.")]
		[Range(1, double.MaxValue, ErrorMessage = "Số tiền mục tiêu phải lớn hơn 0.")]
		public decimal TargetAmount { get; set; }

		[MaxLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
		public string? Note { get; set; }

		[FutureDate]
		[Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
		public DateTimeOffset StartDate { get; set; }

		[FutureDate]
		[DateRange(nameof(StartDate))]
		[Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
		public DateTimeOffset EndDate { get; set; }

		[Required(ErrorMessage = "Loại tiết kiệm là bắt buộc.")]
		public Guid SavingTypeId { get; set; }
		public Guid WalletId { get; set; }
	}
}
