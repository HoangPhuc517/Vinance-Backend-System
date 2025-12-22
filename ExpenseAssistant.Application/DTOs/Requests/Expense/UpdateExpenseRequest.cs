using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class    UpdateExpenseRequest
    {
        [StringLength(255, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        public string? Note { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(1000, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Ngày giao dịch là bắt buộc.")]
        [DataType(DataType.Date)]
        [NotFutureDate]
        public string TransactionDate { get; set; }
        public Guid? DebtId { get; set; }
        public Guid? EventId { get; set; }
        public Guid CategoryId { get; set; }
    }
}
