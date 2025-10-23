
using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.PersonalCategorys
{
    public class CategoriesByUserIdCurrQueryHandler : IRequestHandler<CategoriesByUserIdCurrentQuery, List<CategoryLookupResponse>>
    {
        private readonly IUserContextService _userContextService;
        private readonly ICategoryUtil _categoryLookupService;

        public CategoriesByUserIdCurrQueryHandler(IUserContextService userContextService, ICategoryUtil categoryLookupService)
        {
            _userContextService = userContextService;
            _categoryLookupService = categoryLookupService;
        }

        public async Task<List<CategoryLookupResponse>> Handle(CategoriesByUserIdCurrentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var categories = await _categoryLookupService.GetCategoriesByUserIdAsync(userId);

                if (!string.IsNullOrEmpty(request.Search))
                {
                    categories = categories.Where(c => c.Name.Contains(request.Search)).ToList();
                }
                if (request.Type != null)
                {
                    categories = categories.Where(c => c.Type == request.Type.ToString()).ToList();
                }

                return categories.OrderBy(c => c.Name).ToList();
            }
            catch
            {
                throw;
            }
        }
    }
}
