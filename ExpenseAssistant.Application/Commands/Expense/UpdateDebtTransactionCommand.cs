namespace ExpenseAssistant.Application.Commands.Expense
{
    public class UpdateDebtTransactionCommand(Guid id, UpdateDebtTransactionRequest updateDebtTransactionRequest) : IRequest<bool>
    {
        public Guid Id => id;
        public UpdateDebtTransactionRequest UpdateDebtTransactionRequest => updateDebtTransactionRequest;
    }
}
