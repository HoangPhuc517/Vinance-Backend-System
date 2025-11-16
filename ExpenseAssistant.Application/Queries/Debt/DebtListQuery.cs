using ExpenseAssistant.Application.DTOs.Requests.Debt;
using ExpenseAssistant.Application.DTOs.Responses.Debt;

namespace ExpenseAssistant.Application.Queries.Debt
{
    public class DebtListQuery(GetListDebtRequest getListDebtRequest) : IRequest<GetListDebtResponse>
    {
        public GetListDebtRequest GetListDebtRequest => getListDebtRequest;
    }
}
