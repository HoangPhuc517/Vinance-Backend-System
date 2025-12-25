namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface ISavingGoalUtil
    {
        Task CheckAndUpdateStatus();
        Task<(List<string> UserDeviceToken, Dictionary<Guid, string> Messages)> CheckSavingGoalAsync(TransactionCreatedEvent transaction);
    }
}
