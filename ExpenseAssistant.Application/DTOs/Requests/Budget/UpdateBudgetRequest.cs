using ExpenseAssistant.Application.Validation;

namespace ExpenseAssistant.Application.DTOs.Requests.Budget
{
    public class UpdateBudgetRequest
    {
        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        public string? Note { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
        public decimal Amount { get; set; }
        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
        public DateTimeOffset StartDate { get; set; }
        [FutureDate]
        [Validation.DateRange(nameof(StartDate))]
        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
        public DateTimeOffset EndDate { get; set; }
        [Required(ErrorMessage = "Danh mục là bắt buộc.")]
        public Guid CategoryId { get; set; }
    }
}
