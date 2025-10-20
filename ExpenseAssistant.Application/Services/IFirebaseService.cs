namespace ExpenseAssistant.Application.Services
{
    public interface IFirebaseService
    {
        Task SendNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null);
        Task SendNotificationToUserAsync(string userId, string title, string body, Dictionary<string, string>? data = null);
        Task SendNotificationToAllAsync(string title, string body, Dictionary<string, string>? data = null);
    }
}
