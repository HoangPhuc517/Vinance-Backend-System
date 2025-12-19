namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IBudgetUtil
    {
        Task<(List<string> UserDeviceToken, Dictionary<Guid, string> Messages)> CheckBudgetAsync(TransactionCreatedEvent transaction);
        Task<(List<string> UserDeviceToken, Dictionary<Guid, string> Messages)> CheckBudgetWhenUpdateTransactionAsync(TransactionUpdatedEvent transaction);
        Task CheckAndUpdateStatus();
    }
}
