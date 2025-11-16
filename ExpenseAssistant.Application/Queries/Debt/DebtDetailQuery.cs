using ExpenseAssistant.Application.DTOs.Responses.Debt;

namespace ExpenseAssistant.Application.Queries.Debt
{
    public class DebtDetailQuery(Guid id) : IRequest<GetDebtDetailResponse>
    {
        public Guid Id => id;
    }
}
