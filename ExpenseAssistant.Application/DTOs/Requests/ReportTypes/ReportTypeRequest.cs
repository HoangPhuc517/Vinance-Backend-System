namespace ExpenseAssistant.Application.DTOs.Requests.ReportTypes
{
    public class ReportTypeRequest
    {
        [Required(ErrorMessage = "Yêu cầu phải có Tên Loại Báo Cáo (độ dài 255 ký tự)")]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
