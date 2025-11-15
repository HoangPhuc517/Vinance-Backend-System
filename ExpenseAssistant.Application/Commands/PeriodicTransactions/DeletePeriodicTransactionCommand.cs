namespace ExpenseAssistant.Application.Commands.PeriodicTransactions
{
    public class DeletePeriodicTransactionCommand : IRequest
    {
        public Guid Id { get; set; }
        public DeletePeriodicTransactionCommand(Guid periodicTransactionId)
        {
            Id = periodicTransactionId;
        }
    }
}
