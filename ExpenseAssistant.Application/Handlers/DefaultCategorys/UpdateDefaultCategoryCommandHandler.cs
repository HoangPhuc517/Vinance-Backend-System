using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.DefaultCategorys
{
    public class UpdateDefaultCategoryCommandHandler : IRequestHandler<UpdateDefaultCategoryCommand, CategoryLookupResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        public UpdateDefaultCategoryCommandHandler(IUnitOfWork unitOfWork, ICategoryUtil categoryLookupService, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _categoryLookupService = categoryLookupService;
            _userContextService = userContextService;
        }
        public async Task<CategoryLookupResponse> Handle(UpdateDefaultCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var isAdmin = _userContextService.GetRoles();
                if (!isAdmin.Contains("Admin"))
                {
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);
                }

                var userId = _userContextService.GetUserId();

                var categoryRepository = _unitOfWork.GetRepository<DefaultCategory>();

                var douplicateCategory = await categoryRepository.FirstOrDefaultWithIncludesAsync(
                    predicate: x => x.Name == request.updateDefaultCategoryRequest.Name && 
                                    x.Id != request.Id && 
                                    !x.DeletedTime.HasValue
                );

                if (douplicateCategory != null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);
                }

                var category = await categoryRepository.FirstOrDefaultWithIncludesAsync(
                    predicate: x => x.Id == request.Id &&
                                    !x.DeletedTime.HasValue
                    );

                category.Name = request.updateDefaultCategoryRequest.Name;
                category.Icon = request.updateDefaultCategoryRequest.Icon;
                category.Type = request.updateDefaultCategoryRequest.Type.ToString();
                category.ParentId = request.updateDefaultCategoryRequest.ParentId;

                category.UpdateModifiedProperties(null, userId.ToString());

                await categoryRepository.UpdateAsync(category);
                await _unitOfWork.SaveAsync();
                var categoryLookup = await _categoryLookupService.GetCategoryAsync(category.Id);
                return categoryLookup;
            }
            catch
            {
                throw;
            }
        }
    }
}
