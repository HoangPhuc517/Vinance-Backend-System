using ExpenseAssistant.Domain.Events;

namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IBudgetUtil
    {
        Task<(List<string> UserDeviceToken, List<string> Messages)> CheckBudgetAsync(TransactionCreatedEvent transaction);
        Task CheckAndUpdateStatus();
    }
}
