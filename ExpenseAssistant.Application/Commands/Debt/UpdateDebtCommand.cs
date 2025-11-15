using ExpenseAssistant.Application.DTOs.Requests.Debt;

namespace ExpenseAssistant.Application.Commands.Debt
{
    public class UpdateDebtCommand(Guid id, UpdateDebtRequest updateDebtRequest) : IRequest<bool>
    {
        public Guid Id => id;
        public UpdateDebtRequest UpdateDebtRequest => updateDebtRequest;
    }
}
