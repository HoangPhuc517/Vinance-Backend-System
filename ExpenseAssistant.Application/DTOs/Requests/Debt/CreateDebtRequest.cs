using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseAssistant.Application.DTOs.Requests.Debt
{
    public class CreateDebtRequest
    {
        [StringLength(255, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        public string? Note { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Ngày giao dịch là bắt buộc.")]
        [NotFutureDate]
        public DateTimeOffset TransactionDate { get; set; }
        [Required(ErrorMessage = "Danh mục là bắt buộc.")]
        public Guid CategoryId { get; set; }
        public string? Owner { get; set; }
        public DateTimeOffset? EstimateDate { get; set; }
        [Required(ErrorMessage = "Ví là bắt buộc.")]
        public Guid WalletId { get; set; }
        }
}
