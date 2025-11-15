using ExpenseAssistant.Application.DTOs.Requests.Debt;

namespace ExpenseAssistant.Application.Commands.Debt
{
    public class CreateDebtCommand(CreateDebtRequest createDebtRequest) : IRequest<Guid>
    {
        public CreateDebtRequest CreateDebtRequest => createDebtRequest;
    }
}
