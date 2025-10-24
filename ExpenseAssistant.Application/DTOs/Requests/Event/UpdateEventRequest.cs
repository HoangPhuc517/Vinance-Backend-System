using ExpenseAssistant.Application.Validation;

namespace ExpenseAssistant.Application.DTOs.Requests.Event
{
    public class UpdateEventRequest
    {
        [Required(ErrorMessage = "Tên sự kiện là bắt buộc.")]
        [StringLength(255, ErrorMessage = "Tên sự kiện không được vượt quá 255 ký tự.")]
        public string Name { get; set; } = string.Empty;
        [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
        public decimal Amount { get; set; }
        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        public string? Note { get; set; }
        [FutureDate]
        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
        public DateTimeOffset StartDate { get; set; }
        [Validation.DateRange(nameof(StartDate))]
        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
        public DateTimeOffset EndDate { get; set; }
    }
}
