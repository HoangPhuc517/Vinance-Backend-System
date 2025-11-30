namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface ICategoryUtil
    {
        Task<CategoryLookupResponse> GetCategoryAsync(Guid categoryId);
        Task<Dictionary<Guid, CategoryLookupResponse>> GetCategoriesAsync(IEnumerable<Guid> categoryIds, Guid? userId);
        Task<List<CategoryLookupResponse>> GetCategoriesByUserIdAsync(Guid? userId);
    }
}
