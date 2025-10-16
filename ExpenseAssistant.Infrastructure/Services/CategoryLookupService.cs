namespace ExpenseAssistant.Infrastructure.Services
{
    public class CategoryLookupService : ICategoryLookupService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryLookupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GetCategoryNameAsync(Guid categoryId)
        {
            if (categoryId == Guid.Empty)
                return "Không xác định";

            var defaultCategory = await _unitOfWork.GetRepository<DefaultCategory>()
                                                   .Entities
                                                   .AsNoTracking()
                                                   .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (defaultCategory != null)
                return defaultCategory.Name;

            var personalCategory = await _unitOfWork.GetRepository<PersonalCategory>()
                                                    .Entities
                                                    .AsNoTracking()
                                                    .FirstOrDefaultAsync(c => c.Id == categoryId);

            return personalCategory?.Name ?? "Không xác định";
        }

        public async Task<Dictionary<Guid, string>> GetCategoryNamesAsync(IEnumerable<Guid> categoryIds)
        {
            var ids = categoryIds.Distinct().ToList();
            if (!ids.Any())
                return new Dictionary<Guid, string>();

            var defaultCategories = await _unitOfWork.GetRepository<DefaultCategory>()
                                                     .Entities
                                                     .AsNoTracking()
                                                     .Where(c => ids.Contains(c.Id))
                                                     .Select(c => new { c.Id, c.Name })
                                                     .ToListAsync();

            var personalCategories = await _unitOfWork.GetRepository<PersonalCategory>()
                                                      .Entities
                                                      .AsNoTracking()
                                                      .Where(c => ids.Contains(c.Id))
                                                      .Select(c => new { c.Id, c.Name })
                                                      .ToListAsync();

            return defaultCategories
                    .Concat(personalCategories)
                    .GroupBy(c => c.Id)
                    .ToDictionary(g => g.Key, g => g.Last().Name);
        }
    }
}
