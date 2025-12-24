using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseAssistant.Application.DTOs.Requests.Debt
{
    public class UpdateDebtRequest
    {
        [StringLength(255, ErrorMessage = "Tên không được vượt quá 100 ký tự.")]
        public string? Owner { get; set; }
        [StringLength(255, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        public string? Note { get; set; }
        [FutureDate]
        public DateTimeOffset? EstimateDate { get; set; }
    }
}
