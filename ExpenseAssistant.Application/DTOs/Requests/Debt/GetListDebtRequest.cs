using ExpenseAssistant.Domain.Enums.Debt;

namespace ExpenseAssistant.Application.DTOs.Requests.Debt
{
    public class GetListDebtRequest : BaseGetListRequest
    {
        public string? Search { get; set; }
        public bool IsPaid { get; set; }
        public DebtType? Type { get; set; }
    }
}
