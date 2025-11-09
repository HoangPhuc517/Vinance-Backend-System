using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class CategoryUtil : ICategoryUtil
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryUtil(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryLookupResponse?> GetCategoryAsync(Guid categoryId)
        {
            if (categoryId == Guid.Empty)
                return new CategoryLookupResponse { Name = "Không xác định" };


            var defaultCategory = await _unitOfWork.GetRepository<DefaultCategory>()
                                                   .Entities
                                                   .AsNoTracking()
                                                   .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (defaultCategory != null)
            {
                return new CategoryLookupResponse
                {
                    Id = categoryId,
                    Name = defaultCategory.Name,
                    Type = defaultCategory.Type.ToString(),
                    Icon = defaultCategory.Icon,
                    ParentId = defaultCategory.ParentId,
                    IsPersonal = false
                };
            }


            var personalCategory = await _unitOfWork.GetRepository<PersonalCategory>()
                                                    .Entities
                                                    .AsNoTracking()
                                                    .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (personalCategory != null)
            {
                return new CategoryLookupResponse
                {
                    Id = categoryId,
                    Name = personalCategory.Name,
                    Type = personalCategory.Type.ToString(),
                    Icon = personalCategory.Icon,
                    ParentId = personalCategory.ParentId,
                    DefaultParentId = personalCategory.DefaultParentId,
                    IsPersonal = true
                };
            }

            return new CategoryLookupResponse { Name = "Không xác định" };
        }

        public async Task<Dictionary<Guid, CategoryLookupResponse>> GetCategoriesAsync(IEnumerable<Guid> categoryIds, Guid? userId)
        {
            var ids = categoryIds.Distinct().ToList();
            if (!ids.Any())
                return new Dictionary<Guid, CategoryLookupResponse>();

            var defaultCategories = await _unitOfWork.GetRepository<DefaultCategory>()
                                                     .Entities
                                                     .AsNoTracking()
                                                     .Where(c => ids.Contains(c.Id))
                                                     .Select(c => new
                                                     {
                                                         c.Id,
                                                         Response = new CategoryLookupResponse
                                                         {
                                                             Id = c.Id,
                                                             Name = c.Name,
                                                             Type = c.Type.ToString(),
                                                             Icon = c.Icon,
                                                             ParentId = c.ParentId,
                                                             IsPersonal = false
                                                         }
                                                     })
                                                     .ToListAsync();

            var personalCategories = await _unitOfWork.GetRepository<PersonalCategory>()
                                                      .Entities
                                                      .AsNoTracking()
                                                      .Where(c => ids.Contains(c.Id)
                                                               && (userId == null || c.UserId == userId))
                                                      .Select(c => new
                                                      {
                                                          c.Id,
                                                          Response = new CategoryLookupResponse
                                                          {
                                                              Id = c.Id,
                                                              Name = c.Name,
                                                              Type = c.Type.ToString(),
                                                              Icon = c.Icon,
                                                              ParentId = c.ParentId,
                                                              DefaultParentId = c.DefaultParentId,
                                                              IsPersonal = true
                                                          }
                                                      })
                                                      .ToListAsync();

            var result = defaultCategories
                .Concat(personalCategories)
                .ToDictionary(x => x.Id, x => x.Response);

            return result;
        }

        public async Task<List<CategoryLookupResponse>> GetCategoriesByUserIdAsync(Guid? userId)
        {
            var defaultCategories = await _unitOfWork.GetRepository<DefaultCategory>()
                                                     .Entities
                                                     .AsNoTracking()
                                                     .Select(c => new CategoryLookupResponse
                                                        {
                                                            Id = c.Id,
                                                            Name = c.Name,
                                                            Type = c.Type.ToString(),
                                                            Icon = c.Icon,
                                                            ParentId = c.ParentId,
                                                            IsPersonal = false
                                                     })
                                                     .ToListAsync();

            var personalCategories = await _unitOfWork.GetRepository<PersonalCategory>()
                                                      .Entities
                                                      .AsNoTracking()
                                                      .Where(c => c.UserId == userId)
                                                      .Select(c => new CategoryLookupResponse
                                                          {
                                                              Id = c.Id,
                                                              Name = c.Name,
                                                              Type = c.Type.ToString(),
                                                              Icon = c.Icon,
                                                              ParentId = c.ParentId,
                                                              DefaultParentId = c.DefaultParentId,
                                                              IsPersonal = true
                                                          })
                                                      .ToListAsync();

            var result = defaultCategories.Concat(personalCategories)
                                          .ToList();

            return result;
        }

    }
}
