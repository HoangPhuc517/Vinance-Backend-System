namespace ExpenseAssistant.Application.Services
{
    public interface ICategoryLookupService
    {
        Task<CategoryLookupResponse> GetCategoryAsync(Guid categoryId);
        Task<Dictionary<Guid, CategoryLookupResponse>> GetCategoriesAsync(IEnumerable<Guid> categoryIds);
    }
}
