namespace ExpenseAssistant.Application.Services
{
    public interface IForecastService
    {
        Task<List<ForecastResponse>> GetForecastForUser(Guid userId);
        Task UpdateForecastForUser(Guid userId);

    }
}
