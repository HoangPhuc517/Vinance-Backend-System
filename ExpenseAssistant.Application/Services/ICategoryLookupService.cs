namespace ExpenseAssistant.Application.Services
{
    public interface ICategoryLookupService
    {
        Task<string> GetCategoryNameAsync(Guid categoryId);
        Task<Dictionary<Guid, string>> GetCategoryNamesAsync(IEnumerable<Guid> categoryIds);
    }
}
