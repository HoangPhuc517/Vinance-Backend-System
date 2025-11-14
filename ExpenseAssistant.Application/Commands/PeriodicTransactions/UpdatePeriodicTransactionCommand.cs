namespace ExpenseAssistant.Application.Commands.PeriodicTransactions
{
    public class UpdatePeriodicTransactionCommand : IRequest
    {
        public Guid Id { get; set; }
        public UpdatePeriodicRequest UpdatePeriodicRequest { get; set; }
        public UpdatePeriodicTransactionCommand(Guid id, UpdatePeriodicRequest request)
        {
            Id = id;
            UpdatePeriodicRequest = request;
        }
    }
}
