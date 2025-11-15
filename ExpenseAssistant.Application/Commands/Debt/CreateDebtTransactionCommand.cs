using ExpenseAssistant.Application.DTOs.Requests.Debt;

namespace ExpenseAssistant.Application.Commands.Debt
{
    public class CreateDebtTransactionCommand(CreateDebtTransactionRequest createDebtTransactionRequest) : IRequest<Guid>
    {
        public CreateDebtTransactionRequest CreateDebtTransactionRequest => createDebtTransactionRequest;
    }
}
