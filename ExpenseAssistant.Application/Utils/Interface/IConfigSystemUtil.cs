namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IConfigSystemUtil
    {
        Task<T?> GetAsync<T>(string key, T? defaultValue = default);
        Task SetAsync(string key, string value);
        Task<T?> GetJsonAsync<T>(string key, T? defaultValue = default);
    }
}
