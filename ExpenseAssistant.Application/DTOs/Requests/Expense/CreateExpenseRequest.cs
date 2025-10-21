using ExpenseAssistant.Application.DTOs.Commons.Validate;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class CreateExpenseRequest
    {
        [StringLength(255, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        public string? Note { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Ngày giao dịch là bắt buộc.")]
        [DataType(DataType.DateTime, ErrorMessage = "Ngày giao dịch không hợp lệ.")]
        [NotFutureDate]
        public DateTimeOffset TransactionDate { get; set; }

        [AllowedImage]
        public IFormFile? Invoice { get; set; }

        [Required(ErrorMessage = "Loại chi tiêu là bắt buộc.")]
        public bool IsEvent { get; set; } = false;

        [Required(ErrorMessage = "Danh mục chi tiêu là bắt buộc.")]
        public Guid CategoryId { get; set; }
    }
}
