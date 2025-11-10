namespace ExpenseAssistant.Application.DTOs.Requests.Advertise
{
    public class CreateAdvertiseRequest
    {
        [Required(ErrorMessage = "Tiêu đề là bắt buộc.")]
        [StringLength(255, ErrorMessage = "Tiêu đề không được vượt quá 255 ký tự.")]
        public string Title { get; set; } = null!;
        [Required(ErrorMessage = "Mô tả là bắt buộc.")]
        [StringLength(255, ErrorMessage = "Mô tả không được vượt quá 255 ký tự.")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Hình ảnh là bắt buộc.")]
        public IFormFile ImageUrl { get; set; } = null!;
        [Required(ErrorMessage = "Đường dẫn là bắt buộc.")]
        [StringLength(255, ErrorMessage = "Đường dẫn không được vượt quá 255 ký tự.")]
        public string RedirectUrl { get; set; } = null!;
        [FutureDate]
        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
        public DateTimeOffset StartDate { get; set; }
        [FutureDate]
        [Validation.DateRange(nameof(StartDate))]
        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
        public DateTimeOffset EndDate { get; set; }
    }
}
