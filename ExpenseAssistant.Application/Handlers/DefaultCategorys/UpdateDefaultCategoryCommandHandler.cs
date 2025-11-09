using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Application.Handlers.DefaultCategorys
{
    public class UpdateDefaultCategoryCommandHandler : IRequestHandler<UpdateDefaultCategoryCommand, bool>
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
        public async Task<bool> Handle(UpdateDefaultCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.updateDefaultCategoryRequest;

                var userId = _userContextService.GetUserId();

                var categoryRepository = _unitOfWork.GetRepository<DefaultCategory>();

                var douplicateCategory = await categoryRepository.FirstOrDefaultWithIncludesAsync(
                    predicate: x => x.Name == param.Name && 
                                    x.Id != request.Id && 
                                    !x.DeletedTime.HasValue
                );

                if (douplicateCategory != null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDuplicateCategoryName);
                }

                var category = await categoryRepository.FirstOrDefaultWithIncludesAsync(
                    predicate: x => x.Id == request.Id &&
                                    !x.DeletedTime.HasValue,
                    includes: _ => _.Include(c => c.Children) 
                                    .Include(c => c.PersonalCategories)
                    );

                if (category == null )
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                if (category.ParentId != param.ParentId && param.ParentId != null)
                {
                    if (category.Children.Any() || category.PersonalCategories.Any())
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.CannotUpdateDueToExistingChild);
                    }
                    var parent = await categoryRepository.FirstOrDefaultWithIncludesAsync(
                                        predicate: x => x.Id == param.ParentId
                                                     && !x.DeletedTime.HasValue);
                    if (parent == null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryNotFound);
                    }

                    if (parent.ParentId != null)
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ParentCategoryIsChild);
                    } 

                }
                
                category.Name = param.Name;
                category.Icon = param.Icon;
                category.Type = param.Type.ToString();
                category.ParentId = param.ParentId;

                category.UpdateModifiedProperties(null, userId.ToString());

                await categoryRepository.UpdateAsync(category);
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch
            {
                throw;
            }
        }
    }
}
