namespace ExpenseAssistant.Application.Commands.PeriodicTransactions
{
    public class CreatePeriodicTransactionCommand : IRequest
    {
        public PeriodicTransactionRequest PeriodicTransactionRequest { get; set; }
        public CreatePeriodicTransactionCommand(PeriodicTransactionRequest request)
        {
            PeriodicTransactionRequest = request;
        }
    }
}
